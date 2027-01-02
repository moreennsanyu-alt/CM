using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Win;
using ClinicManager.Attributes;

namespace ClinicManager.Controllers;

public class ForceNewWindowForDetailViewsController : WindowController {
    public ForceNewWindowForDetailViewsController() {
        TargetWindowType = WindowType.Main;
    }

    protected override void OnActivated() {
        base.OnActivated();
        if (Application?.ShowViewStrategy is WinShowViewStrategyBase winShowViewStrategy) {
            winShowViewStrategy.CustomShowView += WinShowViewStrategy_CustomShowView;
        }
    }

    private void WinShowViewStrategy_CustomShowView(object sender, CustomShowViewEventArgs e) {
        if (e.Parameters.CreatedView is not DetailView detailView) {
            return;
        }

        // 1. Check for [OpenInModalWindow] on the business class
        var attr = detailView.ObjectTypeInfo?.FindAttribute<OpenInModalWindowAttribute>(true);
        if (attr == null) {
            return;
        }

        // 2. Exclude nested ListViews so child records continue opening in standard popups
        bool isFromRootListView = e.ShowViewSource?.SourceFrame?.View is ListView sourceListView && sourceListView.IsRoot;
        if (!isFromRootListView) {
            return;
        }

        // 3. Open as a modal window with full action containers instead of replacing the SDI main window
        if (e.Parameters.TargetWindow == TargetWindow.Current) {
            e.Parameters.TargetWindow = TargetWindow.NewModalWindow;
            e.Parameters.Context = TemplateContext.View;
        }
    }

    protected override void OnDeactivated() {
        if (Application?.ShowViewStrategy is WinShowViewStrategyBase winShowViewStrategy) {
            winShowViewStrategy.CustomShowView -= WinShowViewStrategy_CustomShowView;
        }
        base.OnDeactivated();
    }
}
