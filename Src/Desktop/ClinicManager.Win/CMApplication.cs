using System.Runtime;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows;
using System.Windows.Media;
using DryIoc;
using DryIoc.Microsoft.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Regions;
using Container = DryIoc.Container;

namespace ClinicManager.Win;

public abstract class CMApplication : PrismApplication
{
    protected override Rules CreateContainerRules()
    {
        return Rules
            .Default.WithConcreteTypeDynamicRegistrations(reuse: Reuse.Transient)
            .With(Made.Of(FactoryMethod.ConstructorWithResolvableArguments))
            .WithFuncAndLazyWithoutRegistration()
            .WithTrackingDisposableTransients()
            //.WithoutFastExpressionCompiler()
            .WithFactorySelector(Rules.SelectLastRegisteredFactory());
    }

    // App.xaml.cs
    protected override void ConfigureModuleCatalog(IModuleCatalog catalog)
    {
        var moduleTypes = typeof(App)
            .Assembly.GetTypes()
            .Where(t =>
                typeof(IModule).IsAssignableFrom(t)
                && t is { IsAbstract: false, IsInterface: false }
            );

        foreach (var type in moduleTypes)
            catalog.AddModule(type); // WhenAvailable by default
    }

    protected override void ConfigureViewModelLocator()
    {
        ViewModelLocationProvider.SetDefaultViewModelFactory(
            (viewModelType) =>
            {
                return Container.Resolve(viewModelType);
            }
        );

        ViewModelLocationProvider.SetDefaultViewTypeToViewModelTypeResolver(viewType =>
        {
            var viewName = viewType.FullName.Replace(".Views.", ".ViewModels.");
            var assemblyName = viewType.Assembly.FullName;
            string viewModelName;

            if (viewName.EndsWith("Window"))
            {
                var baseName = viewName.Substring(0, viewName.Length - "Window".Length);
                viewModelName = ResolveFirst(
                    assemblyName,
                    baseName + "ViewModel",
                    baseName + "WindowViewModel"
                );
            }
            else if (viewName.EndsWith("Page"))
            {
                var baseName = viewName.Substring(0, viewName.Length - "Page".Length);
                viewModelName = ResolveFirst(
                    assemblyName,
                    baseName + "PageViewModel",
                    baseName + "ViewModel"
                );
            }
            else if (viewName.EndsWith("Control"))
            {
                var baseName = viewName.Substring(0, viewName.Length - "Control".Length);
                viewModelName = ResolveFirst(
                    assemblyName,
                    baseName + "ViewModel",
                    baseName + "ControlViewModel"
                );
            }
            else if (viewName.EndsWith("View"))
            {
                var baseName = viewName.Substring(0, viewName.Length - "View".Length);
                viewModelName = baseName + "ViewModel";
            }
            else
            {
                viewModelName = viewName + "ViewModel";
            }

            return Type.GetType($"{viewModelName}, {assemblyName}");
        });
    }

    private static string ResolveFirst(string assemblyName, string primaryName, string fallbackName)
    {
        return Type.GetType($"{primaryName}, {assemblyName}") != null ? primaryName : fallbackName;
    }
}
