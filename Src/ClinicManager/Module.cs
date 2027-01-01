using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ClinicManager.BO;
using ClinicManager.Controllers;
using ClinicManager.Features.CloneView;
using ClinicManager.Features.MasterDetail;
using ClinicManager.Features.ViewFilters;
using ClinicManager.ModelUpdaters;
using ClinicManager.Services.Internal;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Model.Core;
using DevExpress.ExpressApp.Model.DomainLogics;
using DevExpress.ExpressApp.Model.NodeGenerators;
using DevExpress.ExpressApp.ReportsV2;
using DevExpress.ExpressApp.Security.Strategy;
using DevExpress.ExpressApp.Updating;
using DevExpress.ExpressApp.Xpo;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.BaseImpl.PermissionPolicy;
using DevExpress.Xpo;

namespace ClinicManager;

public sealed partial class ClinicManagerModule : ModuleBase
{
    public const string AppName = "ClinicManager";
    public const string ModelCategory = "ClinicManager";

    static ClinicManagerModule()
    {
        ModelDetailViewLayoutNodesGenerator.EditorsMaxCountForLayoutInFlow = 2;
    }

    public ClinicManagerModule()
    {
        InitializeComponent();
    }

    protected override IEnumerable<Type> GetDeclaredExportedTypes()
    {
        var result = new List<Type>(base.GetDeclaredExportedTypes());
        result.AddRange(new[] { typeof(ApplicationUser), typeof(PermissionPolicyRole) });
        return result;
    }

    public override IEnumerable<ModuleUpdater> GetModuleUpdaters(IObjectSpace objectSpace, Version versionFromDB)
    {
        yield return new PredefinedReportsUpdater(Application, objectSpace, versionFromDB)
            .AddOrderReports()
            .AddCustomerReports()
            .AddProductReports();
        yield return new Db.Updater(objectSpace, versionFromDB);
    }

    public override void Setup(XafApplication application)
    {
        base.Setup(application);
        application.CreateCustomUserModelDifferenceStore += Application_CreateCustomUserModelDifferenceStore;
        application.ObjectSpaceCreated += Application_ObjectSpaceCreated;
        application.CustomizeTemplate += Application_CustomizeTemplate;
    }

    public override void CustomizeTypesInfo(ITypesInfo typesInfo)
    {
        base.CustomizeTypesInfo(typesInfo);
        CalculatedPersistentAliasHelper.CustomizeTypesInfo(typesInfo);
    }

    public override void AddGeneratorUpdaters(ModelNodesGeneratorUpdaters updaters)
    {
        base.AddGeneratorUpdaters(updaters);
        updaters.Add(new CloneViewUpdater(), new DataAccessModeUpdater(), new DashboardViewsModelUpdater());
    }

    private void Application_CustomizeTemplate(object sender, CustomizeTemplateEventArgs e)
    {
        if (e.Template is Form form)
        {
            // BeginInvoke defers centering until after the Shown handlers have run.
            form.Shown += (_, _) => form.BeginInvoke((Action)(() => CenterForm(form)));
        }
    }

    private static void CenterForm(Form form)
    {
        form.WindowState = FormWindowState.Normal;
        var area = Screen.FromControl(form).WorkingArea;
        form.Location = new System.Drawing.Point(
            area.X + (area.Width - form.Width) / 2,
            area.Y + (area.Height - form.Height) / 2);
    }

    private void Application_ObjectSpaceCreated(object sender, ObjectSpaceCreatedEventArgs e)
    {
        if (e.ObjectSpace is NonPersistentObjectSpace nonPersistentObjectSpace)
        {
            nonPersistentObjectSpace.ObjectByKeyGetting += NonPersistentObjectSpace_ObjectByKeyGetting;
        }

        if (e.ObjectSpace is CompositeObjectSpace { Owner: not CompositeObjectSpace } compositeObjectSpace)
        {
            compositeObjectSpace.PopulateAdditionalObjectSpaces((XafApplication)sender);
        }
    }

    private void Application_CreateCustomUserModelDifferenceStore(
        object sender, CreateCustomModelDifferenceStoreEventArgs e)
    {
        var application = (XafApplication)sender;
        var pattern = ConfigurationManager.AppSettings["EmbeddedModels"] ?? @"(\.MDO)|(\.RDO)";

        var models = application.Modules
            .SelectMany(m => m.EmbeddedModels()
                .Select(tuple => tuple with { id = $"{m.Name},{tuple.id}" }))
            .Where(tuple => !Regex.IsMatch(tuple.id, pattern, RegexOptions.Singleline))
            .ToArray();

        foreach (var model in models)
        {
            e.AddExtraDiffStore(model.id, new StringModelStore(model.model));
        }

        if (models.Any())
        {
            e.AddExtraDiffStore("After Setup", new ModelStoreBase.EmptyModelStore());
        }
    }

    private void NonPersistentObjectSpace_ObjectByKeyGetting(object sender, ObjectByKeyGettingEventArgs e)
    {
        if (e.ObjectType.IsAssignableFrom(typeof(Welcome)))
        {
            e.Object = ((IObjectSpace)sender).CreateObject<Welcome>();
        }
    }
}
