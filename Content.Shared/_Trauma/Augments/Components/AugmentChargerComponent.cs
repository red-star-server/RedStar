using Robust.Shared.GameStates;

namespace Content.Shared._Trauma.Augments;

/// <summary>
/// Marker component to indicate that an entity serves as an AugmentCharger organ
/// </summary>
[RegisterComponent, NetworkedComponent]
public sealed partial class AugmentChargerComponent : Component;
