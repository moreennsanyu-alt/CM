namespace ClinicManager.Testing;

public class TestApplication : XafApplication
{
    readonly MemoryDataStoreProvider dataStore = new();

    TestApplication()
    {
        DatabaseVersionMismatch += (_, e) =>
        {
            e.Updater.Update();
            e.Handled = true;
        };
    }

    public static TestApplication Create(
        Action<TestModule> configure = null,
        bool hardReset = false,
        params ModuleBase[] extraModules)
    {
        if (hardReset) ResetTypesInfo();

        var module = new TestModule();
        configure?.Invoke(module);

        var app = new TestApplication();
        foreach (var extra in extraModules) app.Modules.Add(extra);
        app.Modules.Add(module);
        app.ApplicationName = "XafTests";
        app.Setup();
        app.CheckCompatibility();
        return app;
    }

    // Only call this when no other application or object space is alive.
    public static void ResetTypesInfo()
    {
        XpoTypesInfoHelper.Reset();
        XafTypesInfo.HardReset();
        XpoTypesInfoHelper.ForceInitialize();
    }

    protected override LayoutManager CreateLayoutManagerCore(bool simple) => null;

    protected override void CreateDefaultObjectSpaceProvider(
        CreateCustomObjectSpaceProviderEventArgs args)
    {
        args.ObjectSpaceProviders.Add(new XPObjectSpaceProvider(
            dataStore,
            XpoTypesInfoHelper.GetTypesInfo(),
            XpoTypesInfoHelper.GetXpoTypeInfoSource()));
        args.ObjectSpaceProviders.Add(
            new NonPersistentObjectSpaceProvider(TypesInfo, null));
    }

    // For domain component interfaces, returns the generated class.
    public Type EntityType<T>() => TypesInfo.FindTypeInfo(typeof(T)).Type;

    public DetailView DetailViewFor(object obj, IObjectSpace os) =>
        CreateDetailView(os, obj);

    public ListView ListViewFor(Type type)
    {
        var os = CreateObjectSpace(type);
        var id = FindListViewId(type);
        return CreateListView(id, CreateCollectionSource(os, type, id), true);
    }

    // Activates one controller against a view. Dispose the window afterwards.
    public (Window Window, T Controller) Activate<T>(View view)
        where T : Controller, new()
    {
        var controller = CreateController<T>();
        var window = CreateWindow(
            TemplateContext.View, new Controller[] { controller }, false, false);
        window.SetView(view);
        return (window, controller);
    }

    // Builds a property editor directly, without a layout or UI platform.
    public TEditor Editor<TEditor>(DetailView view, string property)
        where TEditor : PropertyEditor
    {
        var model = view.Model.Items.OfType<IModelMemberViewItem>()
            .Single(i => i.Id == property);
        var editor = (TEditor)Activator.CreateInstance(
            typeof(TEditor), view.ObjectTypeInfo.Type, model);
        (editor as IComplexViewItem)?.Setup(view.ObjectSpace, this);
        editor.CurrentObject = view.CurrentObject;
        editor.CreateControl();
        editor.ReadValue();
        return editor;
    }
}
