namespace ClinicManager.Testing;

public sealed class TestModule : ModuleBase
{
    public List<Type> BusinessTypes { get; } = new();
    public List<Type> ControllerTypes { get; } = new();
    public Dictionary<string, Type> DomainComponents { get; } = new();

    protected override IEnumerable<Type> GetDeclaredExportedTypes() => BusinessTypes;
    protected override IEnumerable<Type> GetDeclaredControllerTypes() => ControllerTypes;

    public override void Setup(XafApplication application)
    {
        base.Setup(application);
        foreach (var dc in DomainComponents)
            XafTypesInfo.Instance.RegisterEntity(dc.Key, dc.Value);
    }
}
