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
    private readonly IReadOnlyDictionary<Type, DetailViewLayoutDefinition> layouts;

    public ColumnLayoutUpdater(params DetailViewLayoutDefinition[] layouts) {
        this.layouts = layouts.ToDictionary(layout => layout.ObjectType);
    }

    public override void UpdateNode(ModelNode node) {
        var layout = (IModelViewLayout)node;
        var view = (IModelDetailView)node.Parent;
        var viewType = view.ModelClass.TypeInfo.Type;

        if (layouts.TryGetValue(viewType, out var definition)) {
            UpdateFluentLayout(layout, view, definition);
            return;
        }

        var items = view.Items.OfType<IModelPropertyEditor>()
            .Select(i => new {
                Item = i,
                Attr = i.ModelMember?.MemberInfo.FindAttribute<ColumnAttribute>()
            })
            .ToList();

        // Keep the default layout for classes without [Column]
        if (items.All(x => x.Attr == null)) return;

        ClearLayout(node);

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

    private static void UpdateFluentLayout(
        IModelViewLayout layout,
        IModelDetailView view,
        DetailViewLayoutDefinition definition) {
        var editorsByMember = view.Items.OfType<IModelPropertyEditor>()
            .Where(item => item.ModelMember != null)
            .ToDictionary(item => item.ModelMember!.Name, StringComparer.Ordinal);

        foreach (var memberName in definition.MemberNames) {
            if (!editorsByMember.ContainsKey(memberName)) {
                throw new InvalidOperationException(
                    $"The fluent layout for '{definition.ObjectType.Name}' references '{memberName}', " +
                    "but that property is not present in the Detail View.");
            }
        }

        ClearLayout((IModelNode)layout);
        var root = layout.AddNode<IModelLayoutGroup>("Main");
        root.Direction = FlowDirection.Vertical;

        var assigned = new HashSet<string>(StringComparer.Ordinal);
        foreach (var groupDefinition in definition.Groups) {
            var group = root.AddNode<IModelLayoutGroup>(groupDefinition.Id);
            group.Index = root.NodeCount - 1;
            group.Direction = FlowDirection.Horizontal;

            var columns = groupDefinition.Columns;
            for (var columnIndex = 0; columnIndex < columns.Length; columnIndex++) {
                var columnDefinition = columns[columnIndex];
                var column = group.AddNode<IModelLayoutGroup>(columnDefinition.Id);
                column.Index = columnIndex;
                column.Direction = FlowDirection.Vertical;
                column.RelativeSize = columnDefinition.RelativeSize ?? 100.0 / columns.Length;

                for (var itemIndex = 0; itemIndex < columnDefinition.MemberNames.Length; itemIndex++) {
                    var memberName = columnDefinition.MemberNames[itemIndex];
                    var editor = editorsByMember[memberName];
                    var item = column.AddNode<IModelLayoutViewItem>(((IModelViewItem)editor).Id);
                    item.ViewItem = editor;
                    item.Index = itemIndex;
                    assigned.Add(memberName);
                }
            }
        }

        var remainingEditors = editorsByMember
            .Where(entry => !assigned.Contains(entry.Key))
            .Select(entry => entry.Value)
            .ToArray();
        if (remainingEditors.Length > 0) {
            var additional = root.AddNode<IModelLayoutGroup>("Additional");
            additional.Index = root.NodeCount - 1;
            additional.Direction = FlowDirection.Vertical;
            for (var i = 0; i < remainingEditors.Length; i++) {
                var editor = remainingEditors[i];
                var item = additional.AddNode<IModelLayoutViewItem>(((IModelViewItem)editor).Id);
                item.ViewItem = editor;
                item.Index = i;
            }
        }
    }

    private static void ClearLayout(IModelNode node) {
        for (var i = node.NodeCount - 1; i >= 0; i--) {
            ((IModelNode)node.GetNode(i)).Remove();
        }
    }
