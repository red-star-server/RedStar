using Robust.Shared.Configuration;

namespace Content.Shared.CCVar;

public sealed partial class CCVars
{
    /// <summary>
    /// Allows players to set and show an ERP status on their character.
    /// </summary>
    public static readonly CVarDef<bool> ErpStatus =
        CVarDef.Create("ic.erp_status", true, CVar.SERVER | CVar.REPLICATED);
}
