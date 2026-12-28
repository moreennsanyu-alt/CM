// Place in the WinForms module project.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq.Expressions;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Layout;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Model.NodeGenerators;
using DevExpress.ExpressApp.Win.Layout;
using DevExpress.Utils;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;

public enum Kind { Group, Tabs, Item }

public class Element
{
    public Kind Kind;
    public string Id;
    public bool Horizontal;
    public string Caption, NullText;
    public bool? ShowCaption;
    public Locations? CaptionAt;
    public HorzAlignment? CaptionAlign;
    public double Relative;
    public Size? Min, Max;
    public bool Collapsible, Collapsed;
    public Func<object, bool> VisibleWhen;
    public List<Element> Children = new List<Element>();
}

public abstract class ElementBuilder<TSelf> where TSelf : ElementBuilder<TSelf>
{
    internal readonly Element E;
    internal ElementBuilder(Element e) { E = e; }
    TSelf Me => (TSelf)this;

    public TSelf Caption(string text) { E.Caption = text; E.ShowCaption = true; return Me; }
    public TSelf HideCaption() { E.ShowCaption = false; return Me; }
    public TSelf RelativeSize(double percent) { E.Relative = percent; return Me; }
    public TSelf MinSize(int w, int h = 0) { E.Min = new Size(w, h); return Me; }
    public TSelf MaxSize(int w, int h = 0) { E.Max = new Size(w, h); return Me; }
    public TSelf FixedSize(int w, int h = 0) => MinSize(w, h).MaxSize(w, h);
}

public class ItemBuilder<T> : ElementBuilder<ItemBuilder<T>>
{
    internal ItemBuilder(Element e) : base(e) { }
    public ItemBuilder<T> Placeholder(string text) { E.NullText = text; return this; }
    public ItemBuilder<T> CaptionLocation(Locations at) { E.CaptionAt = at; return this; }
    public ItemBuilder<T> CaptionAlignment(HorzAlignment a) { E.CaptionAlign = a; return this; }
    public ItemBuilder<T> VisibleWhen(Func<T, bool> rule)
    { E.VisibleWhen = o => rule((T)o); return this; }
}

public class GroupBuilder<T> : ElementBuilder<GroupBuilder<T>>
{
    internal GroupBuilder(Element e) : base(e) { }

    // Default for every item inside this group (an item's own setting wins).
    public GroupBuilder<T> CaptionLocation(Locations at) { E.CaptionAt = at; return this; }

    public GroupBuilder<T> Collapsible(bool collapsed = false)
    { E.Collapsible = true; E.Collapsed = collapsed; E.ShowCaption = true; return this; }

    public GroupBuilder<T> VisibleWhen(Func<T, bool> rule)
    { E.VisibleWhen = o => rule((T)o); return this; }

    public GroupBuilder<T> Item(Expression<Func<T, object>> member,
        Action<ItemBuilder<T>> config = null)
    {
        var body = member.Body is UnaryExpression u ? u.Operand : member.Body;
        var parts = new Stack<string>();
        for (var m = body as MemberExpression; m != null; m = m.Expression as MemberExpression)
            parts.Push(m.Member.Name);
        if (parts.Count == 0) throw new ArgumentException("Use x => x.Property");

        var e = new Element { Kind = Kind.Item, Id = string.Join(".", parts) };
        config?.Invoke(new ItemBuilder<T>(e));
        E.Children.Add(e);
        return this;
    }

    public GroupBuilder<T> Row(string id, Action<GroupBuilder<T>> config) => Add(id, true, config);
    public GroupBuilder<T> Column(string id, Action<GroupBuilder<T>> config) => Add(id, false, config);

    public GroupBuilder<T> Tabs(string id, Action<TabsBuilder<T>> config)
    {
        var e = new Element { Kind = Kind.Tabs, Id = id };
        config(new TabsBuilder<T>(e));
        E.Children.Add(e);
        return this;
    }

    GroupBuilder<T> Add(string id, bool horizontal, Action<GroupBuilder<T>> config)
    {
        var e = new Element { Kind = Kind.Group, Id = id, Horizontal = horizontal, ShowCaption = false };
        config(new GroupBuilder<T>(e));
        E.Children.Add(e);
        return this;
    }
}

public class TabsBuilder<T> : ElementBuilder<TabsBuilder<T>>
{
    internal TabsBuilder(Element e) : base(e) { }
    public TabsBuilder<T> Tab(string id, Action<GroupBuilder<T>> config)
    {
        var e = new Element { Kind = Kind.Group, Id = id, Caption = id, ShowCaption = true };
        config(new GroupBuilder<T>(e));
        E.Children.Add(e);
        return this;
    }
}

public static class FormLayouts
{
    internal static readonly Dictionary<string, (Type Type, Element Root)> All =
        new Dictionary<string, (Type, Element)>();

    public static void For<T>(Action<GroupBuilder<T>> config, string viewId = null)
    {
        var root = new Element { Kind = Kind.Group, Id = "Main", ShowCaption = false };
        config(new GroupBuilder<T>(root));
        Inherit(root, null);
        All[viewId ?? typeof(T).Name + "_DetailView"] = (typeof(T), root);
    }

    static void Inherit(Element e, Locations? parent)
    {
        e.CaptionAt = e.CaptionAt ?? parent;
        e.Children.ForEach(c => Inherit(c, e.CaptionAt));
    }
}

// Creates any extra DetailViews (e.g. Customer_Quick_DetailView).
public class FluentViewsUpdater : ModelNodesGeneratorUpdater<ModelViewsNodesGenerator>
{
    public override void UpdateNode(ModelNode node)
    {
        var views = (IModelViews)node;
        foreach (var pair in FormLayouts.All)
        {
            if (views[pair.Key] != null) continue;
            var view = views.AddNode<IModelDetailView>(pair.Key);
            view.ModelClass = views.Application.BOModel.GetClass(pair.Value.Type);
        }
    }
}

// Only the items you list appear in a fluent layout.
public class FluentLayoutUpdater : ModelNodesGeneratorUpdater<ModelDetailViewLayoutNodesGenerator>
{
    public override void UpdateNode(ModelNode node)
    {
        var view = (IModelDetailView)node.Parent;
        if (!FormLayouts.All.TryGetValue(view.Id, out var def)) return;

        var layout = (IModelViewLayout)node;
        for (int i = layout.NodeCount - 1; i >= 0; i--) layout.GetNode(i).Remove();
        Fill(layout.AddNode<IModelLayoutGroup>("Main"), def.Root, view);
    }

    static void Fill(IModelLayoutGroup group, Element e, IModelDetailView view)
    {
        group.Direction = e.Horizontal ? FlowDirection.Horizontal : FlowDirection.Vertical;
        group.ShowCaption = e.ShowCaption ?? true;
        group.Caption = e.Caption ?? e.Id;
        if (e.Relative > 0) group.RelativeSize = e.Relative;

        int index = 0;
        foreach (var child in e.Children)
        {
            if (child.Kind == Kind.Group)
            {
                var g = group.AddNode<IModelLayoutGroup>(child.Id);
                g.Index = index++;
                Fill(g, child, view);
            }
            else if (child.Kind == Kind.Tabs)
            {
                var tabs = group.AddNode<IModelTabbedGroup>(child.Id);
                tabs.Index = index++;
                if (child.Relative > 0) tabs.RelativeSize = child.Relative;
                int t = 0;
                foreach (var page in child.Children)
                {
                    var g = tabs.AddNode<IModelLayoutGroup>(page.Id);
                    g.Index = t++;
                    Fill(g, page, view);
                }
            }
            else AddItem(group, child, view, index++);
        }
    }

    static void AddItem(IModelLayoutGroup group, Element e, IModelDetailView view, int index)
    {
        var viewItem = view.Items[e.Id];
        if (viewItem == null)   // e.g. a nested path such as Address.City
        {
            var editor = view.Items.AddNode<IModelPropertyEditor>(e.Id);
            editor.PropertyName = e.Id;
            viewItem = editor;
        }
        if (e.Caption != null) viewItem.Caption = e.Caption;
        if (e.NullText != null && viewItem is IModelPropertyEditor p) p.NullText = e.NullText;

        var item = group.AddNode<IModelLayoutViewItem>(e.Id);
        item.ViewItem = viewItem;
        item.Index = index;
        if (e.ShowCaption.HasValue) item.ShowCaption = e.ShowCaption.Value;
        if (e.CaptionAt.HasValue) item.CaptionLocation = e.CaptionAt.Value;
        if (e.CaptionAlign.HasValue) item.CaptionHorizontalAlignment = e.CaptionAlign.Value;
        if (e.Relative > 0) item.RelativeSize = e.Relative;
        if (e.Min.HasValue || e.Max.HasValue)
        {
            item.SizeConstraintsType = XafSizeConstraintsType.Custom;
            if (e.Min.HasValue) item.MinSize = e.Min.Value;
            if (e.Max.HasValue) item.MaxSize = e.Max.Value;
        }
    }
}

// Runtime behaviour: collapsing and conditional visibility.
public class FluentLayoutController : ViewController<DetailView>
{
    readonly List<(BaseLayoutItem Item, Func<object, bool> Rule)> rules =
        new List<(BaseLayoutItem, Func<object, bool>)>();
    readonly List<(LayoutControlItem Item, Element E)> captions =
        new List<(LayoutControlItem, Element)>();
    readonly Dictionary<string, Element> elements = new Dictionary<string, Element>();

    protected override void OnActivated()
    {
        base.OnActivated();
        elements.Clear();
        rules.Clear();
        captions.Clear();
        if (!FormLayouts.All.TryGetValue(View.Id, out var def)) return;
        Index(def.Root);
        if (View.LayoutManager is WinLayoutManager manager) manager.ItemCreated += ItemCreated;
        View.CurrentObjectChanged += Refresh;
        ObjectSpace.ObjectChanged += Refresh;
    }

    protected override void OnViewControlsCreated()
    {
        base.OnViewControlsCreated();
        foreach (var (item, e) in captions)
        {
            item.TextVisible = e.ShowCaption ?? true;
            item.TextLocation = e.CaptionAt.Value;
        }
        Refresh(this, EventArgs.Empty);
    }

    protected override void OnDeactivated()
    {
        if (View.LayoutManager is WinLayoutManager manager) manager.ItemCreated -= ItemCreated;
        View.CurrentObjectChanged -= Refresh;
        ObjectSpace.ObjectChanged -= Refresh;
        rules.Clear();
        captions.Clear();
        base.OnDeactivated();
    }

    void Index(Element e)
    {
        elements[e.Id] = e;      // keep ids unique within one layout
        e.Children.ForEach(Index);
    }

    void ItemCreated(object sender, ItemCreatedEventArgs args)
    {
        var id = args.ModelLayoutElement?.Id;
        if (id == null || !elements.TryGetValue(id, out var e)) return;
        if (e.Collapsible && args.Item is LayoutControlGroup g)
        {
            g.ExpandButtonVisible = true;
            g.Expanded = !e.Collapsed;
        }
        if (e.Kind == Kind.Item && e.CaptionAt.HasValue
            && args.Item is LayoutControlItem li)
            captions.Add((li, e));
        if (e.VisibleWhen != null) rules.Add((args.Item, e.VisibleWhen));
    }

    void Refresh(object sender, EventArgs args)
    {
        if (View.CurrentObject == null) return;
        foreach (var (item, rule) in rules)
            item.Visibility = rule(View.CurrentObject)
                ? LayoutVisibility.Always : LayoutVisibility.Never;
    }
}

