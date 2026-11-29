using Content.Client._Sirena.ErpStatus;

namespace Content.Client.Lobby.UI;

public sealed partial class HumanoidProfileEditor
{
    private bool _allowErpStatus;
    private ErpStatusEditor? _erpStatusEditor;

    /// <summary>
    /// Refreshes the ERP status tab based on the ic.erp_status CVAR.
    /// </summary>
    public void RefreshErpStatus()
    {
        if (_allowErpStatus)
        {
            if (_erpStatusEditor != null)
                return;

            _erpStatusEditor = new ErpStatusEditor();
            TabContainer.AddChild(_erpStatusEditor);
            TabContainer.SetTabTitle(TabContainer.ChildCount - 1, Loc.GetString("humanoid-profile-editor-erp-status-tab"));

            _erpStatusEditor.OnErpStatusChanged += OnErpStatusChange;
            _erpStatusEditor.SetErpStatus(Profile?.ErpStatus ?? global::Content.Shared._Sirena.Humanoid.ErpStatus.No);
        }
        else
        {
            if (_erpStatusEditor == null)
                return;

            TabContainer.RemoveChild(_erpStatusEditor);
            _erpStatusEditor.OnErpStatusChanged -= OnErpStatusChange;
            _erpStatusEditor.Dispose();
            _erpStatusEditor = null;
        }
    }

    private void OnErpStatusChange(global::Content.Shared._Sirena.Humanoid.ErpStatus status)
    {
        if (Profile is null)
            return;

        Profile = Profile.WithErpStatus(status);
        SetDirty();
    }

    private void UpdateErpStatusEditor()
    {
        _erpStatusEditor?.SetErpStatus(
            Profile?.ErpStatus ?? global::Content.Shared._Sirena.Humanoid.ErpStatus.No);
    }
}
