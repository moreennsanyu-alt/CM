using System;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.SystemModule;
using ClinicManager.Attributes;

namespace ClinicManager.Controllers;

public class ForceNewWindowForDetailViewsController : ViewController<ListView> {
    private NewObjectViewController newObjectController;
    private ListViewProcessCurrentObjectController processCurrentObjectController;

    public ForceNewWindowForDetailViewsController() {
        // Only target root ListViews (excludes nested ListViews automatically)
        TargetViewNesting = Nesting.Root;
    }

    protected override void OnActivated() {
        base.OnActivated();

        // 1. Intercept "New" action
        newObjectController = Frame.GetController<NewObjectViewController>();
        if (newObjectController != null) {
            newObjectController.NewObjectAction.Executed += NewObjectAction_Executed;
        }

        // 2. Intercept "Edit" action and ListView row double-click
        processCurrentObjectController = Frame.GetController<ListViewProcessCurrentObjectController>();
        if (processCurrentObjectController != null) {
            processCurrentObjectController.CustomizeShowViewParameters += ProcessCurrentObjectController_CustomizeShowViewParameters;
        }
    }

    private void NewObjectAction_Executed(object sender, ActionBaseEventArgs e) {
        ConfigureModalShowViewParameters(e.ShowViewParameters);
    }

    private void ProcessCurrentObjectController_CustomizeShowViewParameters(object sender, CustomizeShowViewParametersEventArgs e) {
        ConfigureModalShowViewParameters(e.ShowViewParameters);
    }

    private void ConfigureModalShowViewParameters(ShowViewParameters parameters) {
        if (parameters?.CreatedView is not DetailView detailView) {
            return;
        }

        // Check if the target business class has [OpenInModalWindow]
        var attr = detailView.ObjectTypeInfo?.FindAttribute<OpenInModalWindowAttribute>(true);
        if (attr == null) {
            return;
        }

        // Intercept Single Window SDI navigation (TargetWindow.Current)
        if (parameters.TargetWindow == TargetWindow.Current) {
            parameters.TargetWindow = TargetWindow.NewModalWindow;
            parameters.Context = TemplateContext.View; // Preserves all standard Ribbon/Toolbar action containers

            // Refresh this parent root ListView when the modal closes after saving
            bool wasCommitted = false;
            IObjectSpace detailOs = detailView.ObjectSpace;
            ListView parentListView = View;

            void OnCommitted(object s, EventArgs args) {
                wasCommitted = true;
            }

            void OnViewClosed(object s, EventArgs args) {
                detailOs.Committed -= OnCommitted;
                detailView.Closed -= OnViewClosed;

                if (wasCommitted && parentListView is { IsDisposed: false }) {
                    parentListView.ObjectSpace.Refresh();
                }
            }

            detailOs.Committed += OnCommitted;
            detailView.Closed += OnViewClosed;
        }
    }

    protected override void OnDeactivated() {
        if (newObjectController != null) {
            newObjectController.NewObjectAction.Executed -= NewObjectAction_Executed;
        }
        if (processCurrentObjectController != null) {
            processCurrentObjectController.CustomizeShowViewParameters -= ProcessCurrentObjectController_CustomizeShowViewParameters;
        }
        base.OnDeactivated();
    }
}
