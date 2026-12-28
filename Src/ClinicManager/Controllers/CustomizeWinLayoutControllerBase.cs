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

    private void TraverseLayout(IEnumerable<IModelViewLayoutElement> elements)
    {
        foreach (IModelViewLayoutElement element in elements)
        {
            if (element is IModelWinLayoutItem winLayoutItem)
            {
                CustomizeLayoutItem(winLayoutItem);
            }
            else if (element is IModelLayoutGroup layoutGroup)
            {
                if (layoutGroup is IModelWinLayoutGroup winLayoutGroup)
                {
                    CustomizeLayoutGroup(winLayoutGroup);
                }
                TraverseLayout(layoutGroup);
            }
            else if (element is IModelTabbedGroup tabbedGroup)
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

    protected static bool IsProperty(IModelWinLayoutItem winLayoutItem, string propertyName)
{
    return winLayoutItem is IModelLayoutItem layoutItem &&
           ((layoutItem is IModelLayoutViewItem layoutViewItem &&
             layoutViewItem.ViewItem is IModelMemberViewItem memberItem &&
             memberItem.PropertyName == propertyName)
            || layoutItem.Id == propertyName);
    }
    
    protected virtual void CustomizeLayoutGroup(IModelWinLayoutGroup layoutGroup)
    {
    }

    protected virtual void CustomizeLayoutItem(IModelWinLayoutItem layoutItem)
    {
    }
}
