using System.Linq;
using System.Text;
using Content.Server._RedStar.Paperwork;
using Content.Server._RedStar.StationGoal;
using Content.Server.Cargo.Components;
using Content.Server.Cargo.Systems;
using Content.Server.Fax;
using Content.Server.MassMedia.Systems;
using Content.Shared._Corvax.CCCVars;
using Content.Shared.Cargo.Components;
using Content.Shared.Fax.Components;
using Content.Shared.GameTicking;
using Content.Shared.Roles;
using Content.Shared.Station.Components;
using Content.Shared.Station.Systems;
using Robust.Server.Player;
using Robust.Shared.Configuration;
using Robust.Shared.Prototypes;
using Robust.Shared.Random;

namespace Content.Server._Corvax.StationGoal;

/// <summary>
/// Handles department goals and their associated paperwork and supplies.
/// </summary>
public sealed partial class StationGoalSystem : EntitySystem
{
    [Dependency] private IPrototypeManager _proto = default!;
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private FaxSystem _fax = default!;
    [Dependency] private NewsSystem _news = default!;
    [Dependency] private IPlayerManager _playerManager = default!;
    [Dependency] private StationSystem _station = default!;
    [Dependency] private CargoSystem _cargo = default!;
    [Dependency] private IConfigurationManager _cfg = default!;
    [Dependency] private PaperworkSystem _paperwork = default!;

    [SubscribeLocalEvent]
    private void OnRoundStarted(RoundStartedEvent ev)
    {
        if (!_cfg.GetCVar(CCCVars.StationGoal))
            return;

        var query = EntityQueryEnumerator<StationGoalComponent>();
        while (query.MoveNext(out var uid, out var station))
        {
            var issued = new List<StationGoalPrototype>();

            foreach (var department in station.Goals.Select(g => _proto.Index(g).Department).Distinct())
            {
                if (!TryPickGoal((uid, station), department, out var goal))
                    continue;

                if (!SendDepartmentGoal(uid, goal, replace: true, announce: false))
                    continue;

                issued.Add(goal);
                Log.Info($"Goal {goal.ID} has been sent to department {department} of station {MetaData(uid).EntityName}");
            }

            if (issued.Count > 0)
                PublishSummaryNews(uid, issued);
        }
    }

    /// <summary>
    /// Picks a random goal of the department from the station pool that fits the current player count.
    /// </summary>
    public bool TryPickGoal(Entity<StationGoalComponent> station,
        ProtoId<DepartmentPrototype> department,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
        out StationGoalPrototype? goal)
    {
        var playerCount = _playerManager.PlayerCount;

        var candidates = station.Comp.Goals
            .Select(g => _proto.Index(g))
            .Where(g => g.Department == department &&
                        playerCount <= (g.MaxPlayers ?? int.MaxValue) &&
                        playerCount >= (g.MinPlayers ?? 0))
            .ToList();

        goal = candidates.Count > 0 ? _random.Pick(candidates) : null;
        return goal != null;
    }

    /// <summary>
    /// Sends a department goal to the department faxes, the captain's fax, and Central Command.
    /// </summary>
    /// <param name="goal"></param>
    /// <param name="replace">Whether the goal replaces current goals of the department or is added to them.</param>
    /// <param name="announce">Whether to publish a news article about the goal.</param>
    /// <param name="station"></param>
    /// <returns>True if at least one station fax received the goal.</returns>
    public bool SendDepartmentGoal(EntityUid station, StationGoalPrototype goal, bool replace, bool announce)
    {
        var stationName = MetaData(station).EntityName;
        var departmentName = GetDepartmentName(goal.Department);

        var goalText = Loc.GetString(
            goal.Text,
            ("station", stationName),
            ("department", departmentName));

        var paperwork = _proto.Index(goal.Paperwork);
        var paperPrototype = _proto.Index(paperwork.PaperPrototype);

        var printout = new FaxPrintout(
            _paperwork.Render(station, paperwork, goalText),
            paperPrototype.Name,
            null,
            paperwork.PaperPrototype,
            null,
            []
        );

        var wasSent = false;

        var query = EntityQueryEnumerator<FaxMachineComponent>();
        while (query.MoveNext(out var faxUid, out var fax))
        {
            var ownStation = _station.GetOwningStation(faxUid) == station;
            var receivesAll = false;
            var receivesDepartment = false;
            var receivesAllStations = false;

            if (TryComp<DepartmentGoalReceiverComponent>(faxUid, out var receiver))
            {
                receivesAll |= receiver.ReceiveAll;
                receivesDepartment = receiver.Departments.Contains(goal.Department);
                receivesAllStations = receiver.ReceiveAllStations;
            }

            if (!receivesAllStations && (!ownStation || !(receivesAll || receivesDepartment)))
                continue;

            _fax.Receive(faxUid, printout, null, fax);

            wasSent = true;
        }

        if (!wasSent)
            return false;

        if (TryComp<StationGoalComponent>(station, out var stationGoal))
        {
            if (replace || !stationGoal.ActiveGoals.TryGetValue(goal.Department, out var goals))
                stationGoal.ActiveGoals[goal.Department] = goals = new List<ProtoId<StationGoalPrototype>>();

            goals.Add(goal.ID);
        }

        if (announce)
            PublishGoalNews(station, goal, replace);

        TryDeliverStartingEquipment(station, goal, departmentName);

        return true;
    }

    private string GetDepartmentName(ProtoId<DepartmentPrototype> department)
    {
        return _proto.TryIndex(department, out var proto)
            ? Loc.GetString(proto.Name)
            : department.Id;
    }

    /// <summary>
    /// Delivers equipment associated with the goal through the cargo system.
    /// </summary>
    private void TryDeliverStartingEquipment(EntityUid station, StationGoalPrototype goal, string departmentName)
    {
        if (goal.StartingEquipment.Count == 0 ||
            !TryComp<StationCargoOrderDatabaseComponent>(station, out var cargoDb) ||
            !TryComp<StationDataComponent>(station, out _) ||
            !TryComp<StationBankAccountComponent>(station, out var bank))
            return;

        foreach (var (productId, amount) in goal.StartingEquipment)
        {
            if (amount <= 0)
                continue;

            var product = _proto.Index(productId);

            _cargo.AddAndApproveOrder(
                station,
                product,
                amount,
                Loc.GetString("station-goal-cargo-sender"),
                Loc.GetString("station-goal-cargo-description"),
                Loc.GetString("station-goal-cargo-destination", ("department", departmentName)),
                cargoDb,
                bank.PrimaryAccount);
        }

        _cargo.TryDeliverAllUndeliveredOrders((station, cargoDb));
    }

    /// <summary>
    /// Publishes a single news article listing the goals issued at round start.
    /// </summary>
    private void PublishSummaryNews(EntityUid station, List<StationGoalPrototype> goals)
    {
        var stationName = MetaData(station).EntityName;

        var content = new StringBuilder();
        content.AppendLine(Loc.GetString("station-goal-news-summary-header", ("station", stationName)));
        content.AppendLine();

        foreach (var goal in goals)
        {
            content.AppendLine(Loc.GetString(
                "station-goal-news-summary-entry",
                ("department", GetDepartmentName(goal.Department)),
                ("goal", Loc.GetString(goal.Name))));
        }

        _news.TryAddNews(
            station,
            Loc.GetString("station-goal-news-title", ("station", stationName)),
            content.ToString().TrimEnd(),
            out _,
            Loc.GetString("station-goal-news-author"));
    }

    /// <summary>
    /// Publishes a short news article about a goal issued mid-round.
    /// </summary>
    private void PublishGoalNews(EntityUid station, StationGoalPrototype goal, bool replace)
    {
        var stationName = MetaData(station).EntityName;

        var content = Loc.GetString(
            replace ? "station-goal-news-replaced" : "station-goal-news-added",
            ("department", GetDepartmentName(goal.Department)),
            ("goal", Loc.GetString(goal.Name)));

        _news.TryAddNews(
            station,
            Loc.GetString("station-goal-news-update-title", ("station", stationName)),
            content,
            out _,
            Loc.GetString("station-goal-news-author"));
    }
}
