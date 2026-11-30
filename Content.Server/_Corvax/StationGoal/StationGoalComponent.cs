using Content.Shared.Roles;
using Robust.Shared.Prototypes;

namespace Content.Server._Corvax.StationGoal;

/// <summary>
/// Station that receives department goals.
/// </summary>
[RegisterComponent]
public sealed partial class StationGoalComponent : Component
{
    /// <summary>
    /// Pool of goals. One goal per department is picked at round start.
    /// </summary>
    [DataField]
    public List<ProtoId<StationGoalPrototype>> Goals = new();

    /// <summary>
    /// Goals currently issued to each department.
    /// </summary>
    [ViewVariables]
    public Dictionary<ProtoId<DepartmentPrototype>, List<ProtoId<StationGoalPrototype>>> ActiveGoals = new();
}
