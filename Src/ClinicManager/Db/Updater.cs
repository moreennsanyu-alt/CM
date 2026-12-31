using Aqua.EnumerableExtensions;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Updating;
using DevExpress.Persistent.BaseImpl;
using ClinicManager.BO;
using ClinicManager.Features.ViewFilters;
using ClinicManager.Services.Internal;

namespace ClinicManager.Db;

public class Updater : ModuleUpdater {
    public Updater(IObjectSpace objectSpace, Version currentDBVersion) :
        base(objectSpace, currentDBVersion){
    }

    public override void UpdateDatabaseBeforeUpdateSchema(){
        base.UpdateDatabaseBeforeUpdateSchema();
         }

    


    public override void UpdateDatabaseAfterUpdateSchema() {
        base.UpdateDatabaseAfterUpdateSchema();
        if (!ObjectSpace.CanInstantiate(typeof(ApplicationUser))) return;
        
            var defaultRole = ObjectSpace.EnsureDefaultRole();
            CreateAdminObjects();
            if (ObjectSpace.ModifiedObjects.Any()){
                CreateClinicRoles();
                CreateViewFilters();
               // ObjectSpace.CreateMailMergeTemplates();
                
            }
            ObjectSpace.CommitChanges();
        
    }

    

    private void CreateClinicRoles()
    => Enum.GetValues(typeof(ClinicRole))
        .Cast<ClinicRole>()
        .Do(role => ObjectSpace.EnsureRole(role))
        .Enumerate();

    private void CreateAdminObjects() {
        var adminName = "Admin";
        ObjectSpace.EnsureUser(adminName).Roles.Add(ObjectSpace.EnsureRole("Administrators", isAdmin: true));
    }

    private void CreateViewFilters(){
        //EmployeeFilters();
        //CustomerFilters();
        //ProductFilters();
        //OrderFilters();
        //DateFilters<Quote>(nameof(Quote.Date));
    }

    
    
    
    

    
}
