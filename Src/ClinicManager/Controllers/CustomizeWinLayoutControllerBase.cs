using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Model;

namespace ClinicManager.Controllers;

public abstract class CustomizeWinLayoutControllerBase<T> : ObjectViewController<DetailView, T>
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
            if (node is IModelWinLayoutItem winLayoutItem)
            {
                CustomizeLayoutItem(winLayoutItem);
            }
            else if (node is IModelWinLayoutGroup winLayoutGroup)
            {
                CustomizeLayoutGroup(winLayoutGroup);
                TraverseLayout(winLayoutGroup);
            }
            else if (node is IModelTabbedGroup tabbedGroup)
            {
                foreach (IModelLayoutGroup tab in tabbedGroup)
                {
                    if (tab is IModelWinLayoutGroup winTab)
                    {
                        CustomizeLayoutGroup(winTab);
                    }
                    TraverseLayout(tab);
                }
            }
        }
    }

    protected virtual void CustomizeLayoutGroup(IModelWinLayoutGroup layoutGroup)
    {
    }

    protected virtual void CustomizeLayoutItem(IModelWinLayoutItem layoutItem)
    {
    }
}
