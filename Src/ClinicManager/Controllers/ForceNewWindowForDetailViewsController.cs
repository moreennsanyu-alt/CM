using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Win;
using ClinicManager.Module.Attributes;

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
        if (e.ShowViewSource?.SourceFrame?.View is not ListView sourceListView || !sourceListView.IsRoot) {
            return;
        }

        // 3. Open as a modal window with full action containers
        if (e.Parameters.TargetWindow == TargetWindow.Current) {
            e.Parameters.TargetWindow = TargetWindow.NewModalWindow;
            e.Parameters.Context = TemplateContext.View;

            // 4. Refresh the parent root ListView whenever the modal DetailView commits changes
            bool wasCommitted = false;
            IObjectSpace detailOs = detailView.ObjectSpace;

            void OnCommitted(object s, System.EventArgs args) {
                wasCommitted = true;
            }

            void OnViewClosed(object s, System.EventArgs args) {
                detailOs.Committed -= OnCommitted;
                detailView.Closed -= OnViewClosed;

                if (wasCommitted && sourceListView is { IsDisposed: false }) {
                    sourceListView.ObjectSpace.Refresh();
                }
            }

            detailOs.Committed += OnCommitted;
            detailView.Closed += OnViewClosed;
        }
    }

    protected override void OnDeactivated() {
        if (Application?.ShowViewStrategy is WinShowViewStrategyBase winShowViewStrategy) {
            winShowViewStrategy.CustomShowView -= WinShowViewStrategy_CustomShowView;
        }
        base.OnDeactivated();
    }
}
