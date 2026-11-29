using Robust.Shared.GameStates;

namespace Content.Shared._Sirena.Humanoid;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class ErpStatusComponent : Component
{
    [DataField, AutoNetworkedField]
    public ErpStatus Status = ErpStatus.No;
}
