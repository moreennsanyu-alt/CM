using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.Persistent.Base;

namespace ClinicManager.Controllers;

public abstract class CreateNewInNewWindowViewController<TObject> : ViewController
    where TObject : class
{
    public SimpleAction CreateAction { get; }

    protected CreateNewInNewWindowViewController()
    {
        TargetObjectType = typeof(TObject);

        CreateAction = new SimpleAction(this,
            $"CreateNewInNewWindow_{typeof(TObject).Name}",
            PredefinedCategory.ObjectsCreation)
        {
            Caption = $"New {typeof(TObject).Name}",
            ImageName = "Action_New"
        };
        CreateAction.Execute += CreateAction_Execute;
    }

    private void CreateAction_Execute(object sender, SimpleActionExecuteEventArgs e)
    {
        IObjectSpace os = Application.CreateObjectSpace(typeof(TObject));
        TObject obj = os.CreateObject<TObject>();
        InitializeObject(os, obj);

        DetailView detailView = Application.CreateDetailView(os, obj);
        detailView.ViewEditMode = ViewEditMode.Edit;

        os.Committed += (s, args) =>
        {
            if (View?.ObjectSpace is { IsModified: false } source)
                source.Refresh();
        };

        var closer = Application.CreateController<CloseOnSaveController>();
        closer.Active["OpenedByCode"] = true;

        e.ShowViewParameters.CreatedView = detailView;
        e.ShowViewParameters.TargetWindow = TargetWindow.NewModalWindow;
        e.ShowViewParameters.Context = TemplateContext.View;
        e.ShowViewParameters.Controllers.Add(closer);
    }

    protected virtual void InitializeObject(IObjectSpace os, TObject obj) { }
}

public class CloseOnSaveController : ViewController<DetailView>
{
    private ModificationsController modifications;

    public CloseOnSaveController()
    {
        Active["OpenedByCode"] = false;
    }

    protected override void OnActivated()
    {
        base.OnActivated();
        modifications = Frame.GetController<ModificationsController>();
        if (modifications != null)
            modifications.SaveAction.Executed += SaveAction_Executed;
    }

    protected override void OnDeactivated()
    {
        if (modifications != null)
            modifications.SaveAction.Executed -= SaveAction_Executed;
        base.OnDeactivated();
    }

    private void SaveAction_Executed(object sender, ActionBaseEventArgs e)
    {
        View.Close();
    }
}

