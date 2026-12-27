using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Model;
using System;
using System.Collections.Generic;

namespace ClinicManager.Controllers
{
    public abstract class AutoShowGroupCaptionControllerBase : ViewController<DetailView>
    {
        private readonly HashSet<string> _targetGroupIds;

        protected AutoShowGroupCaptionControllerBase(params string[] groupIds)
        {
            _targetGroupIds = groupIds != null
                ? new HashSet<string>(groupIds, StringComparer.OrdinalIgnoreCase)
                : new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        }

        protected override void OnViewControlsCreating()
        {
            base.OnViewControlsCreating();

            if (_targetGroupIds.Count > 0 && View?.Model?.Layout != null)
            {
                EnableGroupCaptions(View.Model.Layout);
            }
        }

        private void EnableGroupCaptions(IEnumerable<IModelViewLayoutElement> layoutElements)
        {
            foreach (var element in layoutElements)
            {
                if (element is IModelLayoutGroup group)
                {
                    if (_targetGroupIds.Contains(group.Id))
                    {
                        group.ShowCaption = true;
                    }

                    EnableGroupCaptions(group);
                }
            }
        }
    }
}
