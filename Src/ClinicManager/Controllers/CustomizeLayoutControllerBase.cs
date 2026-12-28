using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Model;

namespace ClinicManager.Controllers;

public abstract class CustomizeLayoutControllerBase<T> : ObjectViewController<DetailView, T>
{
    protected override void OnActivated()
    {
        base.OnActivated();
        if (View?.Model?.Layout != null)
        {
            TraverseLayout(View.Model.Layout);
        }
    }

    private void TraverseLayout(IModelViewLayout layoutNode)
    {
        foreach (IModelNode node in layoutNode)
        {
            if (node is IModelLayoutItem layoutItem)
            {
                CustomizeLayoutItem(layoutItem);
            }
            else if (node is IModelLayoutGroup layoutGroup)
            {
                CustomizeLayoutGroup(layoutGroup);
                TraverseLayout(layoutGroup);
            }
            else if (node is IModelTabbedGroup tabbedGroup)
            {
                foreach (IModelLayoutGroup tab in tabbedGroup)
                {
                    CustomizeLayoutGroup(tab);
                    TraverseLayout(tab);
                }
            }
        }
    }

    protected virtual void CustomizeLayoutGroup(IModelLayoutGroup layoutGroup)
    {
    }

    protected virtual void CustomizeLayoutItem(IModelLayoutItem layoutItem)
    {
    }
}
