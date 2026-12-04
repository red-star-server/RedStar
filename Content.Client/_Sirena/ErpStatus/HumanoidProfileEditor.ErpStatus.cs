using Content.Client._Sirena.ErpStatus;
using Content.Shared.CCVar;
using HumanoidErpStatus = Content.Shared._Sirena.Humanoid.ErpStatus;

namespace Content.Client.Lobby.UI;

public sealed partial class HumanoidProfileEditor
{
    private ErpStatusEditor? _erpStatusEditor;

    /// <summary>
    /// Refreshes the ERP status tab based on the ic.erp_status CVAR.
    /// </summary>
    public void RefreshErpStatus()
    {
        if (_cfgManager.GetCVar(CCVars.ErpStatus))
        {
            if (_erpStatusEditor != null)
                return;

            _erpStatusEditor = new ErpStatusEditor();
            TabContainer.AddChild(_erpStatusEditor);
            TabContainer.SetTabTitle(TabContainer.ChildCount - 1, Loc.GetString("humanoid-profile-editor-erp-status-tab"));

            _erpStatusEditor.OnErpStatusChanged += OnErpStatusChange;
            _erpStatusEditor.SetErpStatus(Profile?.ErpStatus ?? HumanoidErpStatus.No);
        }
        else
        {
            if (_erpStatusEditor == null)
                return;

            TabContainer.RemoveChild(_erpStatusEditor);
            _erpStatusEditor.OnErpStatusChanged -= OnErpStatusChange;
            _erpStatusEditor = null;
        }
    }

    private void OnErpStatusChange(HumanoidErpStatus status)
    {
        if (Profile is null)
            return;

        Profile = Profile.WithErpStatus(status);
        SetDirty();
    }

    private void UpdateErpStatusEditor()
    {
        _erpStatusEditor?.SetErpStatus(
            Profile?.ErpStatus ?? HumanoidErpStatus.No);
    }
}
