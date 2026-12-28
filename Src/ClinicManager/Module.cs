using System;
using System.Collections.Generic;
﻿using System.ComponentModel;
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
using ClinicManager.Model.Layout;


namespace ClinicManager;

public sealed partial class ClinicManagerModule : ModuleBase 
{
        public const string AppName = "ClinicManager";
        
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
            // Manage various aspects of the application UI and behavior at the module level.
        }
   
        public override void CustomizeTypesInfo(ITypesInfo typesInfo) 
        {
            base.CustomizeTypesInfo(typesInfo);
            CalculatedPersistentAliasHelper.CustomizeTypesInfo(typesInfo);
        }

        public override void AddGeneratorUpdaters(ModelNodesGeneratorUpdaters updaters) {
            base.AddGeneratorUpdaters(updaters);
            updaters.Add(new ColumnLayoutUpdater(
                FluentDetailViewLayout.For<Contact>()
                    .HorizontalGroup("ContactDetails", group => group
                        .Column("Identity", 50, column => column.Property(item => item.Name))
                        .Column("Communication", 50, column => column.Property(item => item.Email)))
                    .Build()));
        }
}
