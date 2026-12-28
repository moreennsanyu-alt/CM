using System;
using System.Linq;
using DevExpress.ExpressApp.Layout;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Model.Core;
using DevExpress.ExpressApp.Model.NodeGenerators;
using FlowDirection = DevExpress.ExpressApp.Layout.FlowDirection;

namespace ClinicManager.Model.Layout;

public class ColumnLayoutUpdater
    : ModelNodesGeneratorUpdater<ModelDetailViewLayoutNodesGenerator> {
    public override void UpdateNode(ModelNode node) {
        var layout = (IModelViewLayout)node;
        var view = (IModelDetailView)node.Parent;

        var items = view.Items.OfType<IModelPropertyEditor>()
            .Select(i => new {
                Item = i,
                Attr = i.ModelMember?.MemberInfo.FindAttribute<ColumnAttribute>()
            })
            .ToList();

        // Keep the default layout for classes without [Column]
        if (items.All(x => x.Attr == null)) return;

        for (int i = node.NodeCount - 1; i >= 0; i--)
    ((IModelNode)node.GetNode(i)).Remove();

        var row = layout.AddNode<IModelLayoutGroup>("Main");
        row.Direction = FlowDirection.Horizontal;

        var columns = items.GroupBy(x => x.Attr?.Column ?? 1)
                           .OrderBy(g => g.Key)
                           .ToList();

        foreach (var col in columns) {
            var group = row.AddNode<IModelLayoutGroup>("Column" + col.Key);
            group.Index = col.Key;
            group.Direction = FlowDirection.Vertical;

            var size = col.Max(x => x.Attr?.Size ?? 0);
            group.RelativeSize = size > 0 ? size : 100.0 / columns.Count;

            int index = 0;
            foreach (var x in col) {
    var item = group.AddNode<IModelLayoutViewItem>(((IModelViewItem)x.Item).Id);
    item.ViewItem = x.Item;
    item.Index = index++;
}
            }
        }
    }
    }
