using Content.Shared._RedStar.Paperwork;
using Content.Shared.Cargo.Prototypes;
using Content.Shared.Roles;
using Robust.Shared.Prototypes;

namespace Content.Server._Corvax.StationGoal;

[Prototype]
public sealed partial class StationGoalPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <summary>
    /// Department responsible for this goal. Only one goal per department is issued at round start.
    /// </summary>
    [DataField(required: true)]
    public ProtoId<DepartmentPrototype> Department { get; private set; }

    /// <summary>
    /// Short goal name used in news summaries.
    /// </summary>
    [DataField(required: true)]
    public LocId Name { get; private set; }

    [DataField(required: true)]
    public LocId Text { get; private set; }

    [DataField(required: true)]
    public ProtoId<PaperworkPrototype> Paperwork { get; private set; }

    [DataField]
    public int? MinPlayers;

    [DataField]
    public int? MaxPlayers;

    /// <summary>
    /// Cargo products and their quantities delivered when this goal is issued.
    /// </summary>
    [DataField]
    public Dictionary<ProtoId<CargoProductPrototype>, int> StartingEquipment = [];
}
