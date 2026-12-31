using System;
using System.Collections.Generic;
﻿using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Configuration;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.BaseImpl.PermissionPolicy;
using DevExpress.ExpressApp.Model;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.Updating;
using DevExpress.ExpressApp.Model.Core;
using DevExpress.ExpressApp.Model.DomainLogics;
using DevExpress.ExpressApp.Model.NodeGenerators;
using DevExpress.Xpo;
using DevExpress.ExpressApp.Xpo;
using System.Reflection;
using DevExpress.ExpressApp.Security.Strategy;
using DevExpress.Persistent.BaseImpl.PermissionPolicy;
//using ClinicManager.Model.Layout;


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
            List<Type> result = new List<Type>(base.GetDeclaredExportedTypes());
            result.AddRange(new Type[] { typeof(PermissionPolicyUser), typeof(PermissionPolicyRole) });
            return result;
        }
    
        public override IEnumerable<ModuleUpdater> GetModuleUpdaters(IObjectSpace objectSpace, Version versionFromDB)
        {
            ModuleUpdater updater = new Db.Updater(objectSpace, versionFromDB);
            return new ModuleUpdater[] { updater };
        }
    
        public override void Setup(XafApplication application) 
        {
            base.Setup(application);
            application.CreateCustomUserModelDifferenceStore +=
            Application_CreateCustomUserModelDifferenceStore;
        }
   
        public override void CustomizeTypesInfo(ITypesInfo typesInfo) 
        {
            base.CustomizeTypesInfo(typesInfo);
            CalculatedPersistentAliasHelper.CustomizeTypesInfo(typesInfo);
        }

        private void Application_CreateCustomUserModelDifferenceStore(
        object sender, CreateCustomModelDifferenceStoreEventArgs e)
    {
        var application = (XafApplication)sender;

        var models = application.Modules.SelectMany(m => m.EmbeddedModels().Select(tuple => tuple with { id = $"{m.Name},{tuple.id}" }))
                            .Where(tuple => {
                                var pattern = ConfigurationManager.AppSettings["EmbeddedModels"]??@"(\.MDO)|(\.RDO)";
                                return !Regex.IsMatch(tuple.id, pattern, RegexOptions.Singleline);
                            })
                            .ToArray();
                        foreach (var model in models){
                            e.AddExtraDiffStore(model.id, new StringModelStore(model.model));
                        }

                        if (models.Any()){
                            e.AddExtraDiffStore("After Setup", new ModelStoreBase.EmptyModelStore());
                        }
        }

        public override void AddGeneratorUpdaters(ModelNodesGeneratorUpdaters updaters) {
    base.AddGeneratorUpdaters(updaters);
   // updaters.Add(new ColumnLayoutUpdater());
        }
}
