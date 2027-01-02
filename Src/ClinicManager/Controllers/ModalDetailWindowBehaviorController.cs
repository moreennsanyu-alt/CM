using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.ExpressApp.Templates;
using DevExpress.ExpressApp.Win;
using ClinicManager.Attributes;

namespace ClinicManager.Controllers;

public class ModalDetailWindowBehaviorController : ViewController<DetailView> {
    private ModificationsController modificationsController;
    private OpenInModalWindowAttribute modalAttribute;

    protected override void OnActivated() {
        base.OnActivated();

        // Only apply to non-main windows using full TemplateContext.View
        if (Frame is not WinWindow winWindow || winWindow.IsMain || Frame.Context != TemplateContext.View) {
            return;
        }

        modalAttribute = View.ObjectTypeInfo?.FindAttribute<OpenInModalWindowAttribute>(true);
        if (modalAttribute == null) {
            return;
        }

        // 1. Disable XAF's user model form-state persistence (X/Y/Width/Height/WindowState)
        DisableFormStatePersistence(winWindow);

        // 2. Size and center the modal window once its Form handle is ready
        if (winWindow.Form != null) {
            AttachFormPositioning(winWindow.Form);
        } else {
            winWindow.TemplateChanged += WinWindow_TemplateChanged;
        }

        // 3. Auto-close when clicking "Save" (without affecting "Save and New")
        modificationsController = Frame.GetController<ModificationsController>();
        if (modificationsController != null) {
            modificationsController.SaveAction.Executed += SaveAction_Executed;
        }
    }

    private void WinWindow_TemplateChanged(object sender, EventArgs e) {
        if (sender is WinWindow winWindow) {
            DisableFormStatePersistence(winWindow);

            if (winWindow.Form != null) {
                winWindow.TemplateChanged -= WinWindow_TemplateChanged;
                AttachFormPositioning(winWindow.Form);
            }
        }
    }

    private static void DisableFormStatePersistence(WinWindow winWindow) {
        // Prevent the template from reading/writing size & location to Model.User.xafml
        if (winWindow.Template is ISupportStoreSettings storeSettingsTemplate) {
            storeSettingsTemplate.NeedStoreSettings = false;
        }
    }

    private void AttachFormPositioning(Form form) {
        void PositionForm() {
            if (form.IsDisposed) return;

            Rectangle workArea = Screen.FromControl(form).WorkingArea;
            int width = (int)(workArea.Width * (modalAttribute.WidthPercent / 100.0));
            int height = (int)(workArea.Height * (modalAttribute.HeightPercent / 100.0));

            form.WindowState = FormWindowState.Normal;
            form.StartPosition = FormStartPosition.Manual;
            form.Bounds = new Rectangle(
                workArea.Left + (workArea.Width - width) / 2,
                workArea.Top + (workArea.Height - height) / 2,
                width,
                height
            );
        }

        // Apply immediately before first paint and re-confirm after Shown
        PositionForm();
        form.Shown += (_, _) => form.BeginInvoke((Action)PositionForm);
    }

    private void SaveAction_Executed(object sender, ActionBaseEventArgs e) {
        // Close the modal window right after Save succeeds
        View?.Close();
    }

    protected override void OnDeactivated() {
        if (Frame is WinWindow winWindow) {
            winWindow.TemplateChanged -= WinWindow_TemplateChanged;
        }
        if (modificationsController != null) {
            modificationsController.SaveAction.Executed -= SaveAction_Executed;
        }
        base.OnDeactivated();
    }
}
