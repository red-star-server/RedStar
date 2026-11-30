using System.Linq;
using Content.Server.Administration;
using Content.Server.Commands;
using Content.Shared.Administration;
using Content.Shared.Roles;
using Robust.Shared.Console;
using Robust.Shared.Prototypes;

namespace Content.Server._Corvax.StationGoal;

[AdminCommand(AdminFlags.Fun)]
public sealed partial class StationGoalCommand : IConsoleCommand
{
    [Dependency] private IEntityManager _entManager = default!;
    [Dependency] private IPrototypeManager _prototypeManager = default!;

    public string Command => "departmentgoal";
    public string Description => Loc.GetString("department-goal-command-description");
    public string Help => Loc.GetString("department-goal-command-help-text", ("command", Command));

    public void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (args.Length < 2 || args.Length > 4)
        {
            shell.WriteError(Loc.GetString("shell-wrong-arguments-number"));
            return;
        }

        if (!_prototypeManager.TryIndex<DepartmentPrototype>(args[0], out var department))
        {
            shell.WriteError($"No department found with ID {args[0]}!");
            return;
        }

        if (!_prototypeManager.TryIndex<StationGoalPrototype>(args[1], out var goal))
        {
            shell.WriteError($"No station goal found with ID {args[1]}!");
            return;
        }

        if (goal.Department.Id != department.ID)
        {
            shell.WriteError($"Goal {goal.ID} belongs to {goal.Department.Id}, not {department.ID}.");
            return;
        }

        var replace = true;
        string? stationArgument = null;

        if (args.Length >= 3)
        {
            if (args[2].Equals("add", StringComparison.OrdinalIgnoreCase))
                replace = false;
            else if (!args[2].Equals("replace", StringComparison.OrdinalIgnoreCase))
                stationArgument = args[2];
        }

        if (args.Length == 4)
        {
            if (stationArgument == null)
            {
                shell.WriteError("A station EntityUid must come before the add/replace option.");
                return;
            }

            if (args[3].Equals("add", StringComparison.OrdinalIgnoreCase))
                replace = false;
            else if (!args[3].Equals("replace", StringComparison.OrdinalIgnoreCase))
            {
                shell.WriteError("Expected add or replace as the final argument.");
                return;
            }
        }

        EntityUid station;
        if (stationArgument != null)
        {
            if (!NetEntity.TryParse(stationArgument, out var stationNet) || !_entManager.TryGetEntity(stationNet, out var stationEntity))
            {
                shell.WriteError($"Failed to parse station EntityUid '{stationArgument}'.");
                return;
            }

            station = stationEntity.Value;
            if (!_entManager.HasComponent<StationGoalComponent>(station))
            {
                shell.WriteError($"Entity {stationArgument} does not have station goals.");
                return;
            }
        }
        else
        {
            var query = _entManager.EntityQueryEnumerator<StationGoalComponent>();
            EntityUid? foundStation = null;
            while (query.MoveNext(out var uid, out _))
            {
                if (foundStation != null)
                {
                    shell.WriteError("Multiple stations have goals; provide a station EntityUid.");
                    return;
                }

                foundStation = uid;
            }

            if (foundStation == null)
            {
                shell.WriteError("No station with goals was found.");
                return;
            }

            station = foundStation.Value;
        }

        var stationGoalSystem = _entManager.System<StationGoalSystem>();
        if (!stationGoalSystem.SendDepartmentGoal(station, goal, replace, announce: true))
            shell.WriteError("Department goal was not sent: no matching station fax received it.");
    }

    public CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        switch (args.Length)
        {
            case 1:
                var departments = _prototypeManager
                    .EnumeratePrototypes<DepartmentPrototype>()
                    .Select(p => new CompletionOption(p.ID));

                return CompletionResult.FromHintOptions(departments, Loc.GetString("department-goal-command-arg-department"));
            case 2:
                if (!_prototypeManager.TryIndex<DepartmentPrototype>(args[0], out var department))
                    return CompletionResult.Empty;

                var goals = _prototypeManager
                    .EnumeratePrototypes<StationGoalPrototype>()
                    .Where(p => p.Department.Id == department.ID)
                    .Select(p => new CompletionOption(p.ID));

                return CompletionResult.FromHintOptions(goals, Loc.GetString("department-goal-command-arg-goal"));
            case 3:
                var options = ContentCompletionHelper.StationIds(_entManager)
                    .Concat([new CompletionOption("add"), new CompletionOption("replace")]);

                return CompletionResult.FromHintOptions(options, Loc.GetString("department-goal-command-arg-station-or-mode"));
            case 4:
                return CompletionResult.FromHintOptions(
                    [new CompletionOption("add"), new CompletionOption("replace")],
                    Loc.GetString("department-goal-command-arg-mode"));
        }
        return CompletionResult.Empty;
    }
}
