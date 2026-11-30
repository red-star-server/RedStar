using Content.Shared.Roles;
using Robust.Shared.Prototypes;

namespace Content.Server._RedStar.StationGoal;

/// <summary>
/// Fax machine that prints department goals issued to its station.
/// </summary>
[RegisterComponent]
public sealed partial class DepartmentGoalReceiverComponent : Component
{
    /// <summary>
    /// Departments whose goals this fax receives.
    /// </summary>
    [DataField]
    public HashSet<ProtoId<DepartmentPrototype>> Departments = new();

    /// <summary>
    /// Receive copies of goals for every department of the owning station.
    /// </summary>
    [DataField]
    public bool ReceiveAll;

    /// <summary>
    /// Receive goals for all stations, not just the owning station.
    /// </summary>
    [DataField]
    public bool ReceiveAllStations;
}
