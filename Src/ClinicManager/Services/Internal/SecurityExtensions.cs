using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using DevExpress.ExpressApp.Security;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.BaseImpl.PermissionPolicy;
using ClinicManager.BO;
using static DevExpress.ExpressApp.Security.SecurityOperations;
using static DevExpress.ExpressApp.SystemModule.CurrentUserIdOperator;
using static DevExpress.Persistent.Base.SecurityPermissionState;
using static ClinicManager.ModelUpdaters.DashboardViewsModelUpdater;
using static ClinicManager.ModelUpdaters.NavigationItemsModelUpdater;

namespace ClinicManager.BO{
    public enum ClinicRole{
        Administrator,
        PracticeManager,
        Doctor,
        ClinicalOfficer,
        Dentist,
        Nurse,
        Midwife,
        Pharmacist,
        LabTechnician,
        Radiographer,
        Receptionist,
        Cashier,
        Accountant,
        InventoryManager,
        HumanResources,
        IT
    }
}

namespace ClinicManager.Services.Internal{
    static class SecurityExtensions{
        const string DefaultRoleName = "Default";

        private static readonly Type[] PatientTypes = { };
        private static readonly Type[] StaffTypes = { };
        private static readonly Type[] AppointmentTypes = { };
        private static readonly Type[] ClinicalTypes = { };
        private static readonly Type[] PharmacyTypes = { };
        private static readonly Type[] LaboratoryTypes = { };
        private static readonly Type[] RadiologyTypes = { };
        private static readonly Type[] BillingTypes = { };
        private static readonly Type[] InventoryTypes = { };

        public static bool CanRead(this XafApplication application,Type objectType)
            => application.Security.IsGranted(new PermissionRequest(objectType, Read));

        public static bool CanRead<T>(this ActionBase action, Expression<Func<T, bool>> expression){
            var objectSpace = action.View()?.ObjectSpace;
            return objectSpace?.CanRead(expression, action.Application) ?? action.Application.CanRead(expression);
        }

        public static bool CanRead<T>(this XafApplication application, Expression<Func<T,bool>> expression){
            using var objectSpace = application.CreateObjectSpace(typeof(T));
            return objectSpace.CanRead(expression,application);
        }

        private static bool CanRead<T>(this IObjectSpace objectSpace, Expression<Func<T, bool>> expression, XafApplication application){
            var target = objectSpace.GetObjectsQuery<T>().FirstOrDefault(expression);
            return target != null && application.CanRead(objectSpace, typeof(T), target);
        }

        public static bool CanRead(this XafApplication application,IObjectSpace objectSpace,Type objectType,object targetObject)
            => application.Security.IsGranted(new PermissionRequest(objectSpace, objectType, Read, targetObject));

        public static bool IsGranted(this ISecurityStrategyBase security, PermissionRequest permissionRequest)
            => ((IRequestSecurity)security).IsGranted(permissionRequest);

        public static PermissionPolicyRole EnsureRole(this IObjectSpace objectSpace,string roleName,Action<PermissionPolicyRole> initialize = null,bool isAdmin=false)
            => objectSpace.EnsureObject<PermissionPolicyRole>(r => r.Name == roleName, role => {
                role.Name = roleName;
                role.IsAdministrative = isAdmin;
                initialize?.Invoke(role);
            });

        public static PermissionPolicyRole EnsureRole(this IObjectSpace objectSpace,ClinicRole clinicRole)
            => objectSpace.EnsureRole(clinicRole.ToString(), role => {
                switch (clinicRole){
                    case ClinicRole.Administrator: role.AddAdministratorPermissions(); break;
                    case ClinicRole.PracticeManager: role.AddPracticeManagerPermissions(); break;
                    case ClinicRole.Doctor: role.AddDoctorPermissions(); break;
                    case ClinicRole.ClinicalOfficer: role.AddClinicalOfficerPermissions(); break;
                    case ClinicRole.Dentist: role.AddDentistPermissions(); break;
                    case ClinicRole.Nurse: role.AddNursePermissions(); break;
                    case ClinicRole.Midwife: role.AddMidwifePermissions(); break;
                    case ClinicRole.Pharmacist: role.AddPharmacistPermissions(); break;
                    case ClinicRole.LabTechnician: role.AddLabTechnicianPermissions(); break;
                    case ClinicRole.Radiographer: role.AddRadiographerPermissions(); break;
                    case ClinicRole.Receptionist: role.AddReceptionistPermissions(); break;
                    case ClinicRole.Cashier: role.AddCashierPermissions(); break;
                    case ClinicRole.Accountant: role.AddAccountantPermissions(); break;
                    case ClinicRole.InventoryManager: role.AddInventoryManagerPermissions(); break;
                    case ClinicRole.HumanResources: role.AddHRPermissions(); break;
                    case ClinicRole.IT: role.AddITPermissions(); break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(clinicRole), clinicRole, null);
                }
            }, clinicRole == ClinicRole.Administrator);

        private static void AddAdministratorPermissions(this PermissionPolicyRole role){ }
        private static void AddPracticeManagerPermissions(this PermissionPolicyRole role){ }
        private static void AddDoctorPermissions(this PermissionPolicyRole role){ }
        private static void AddClinicalOfficerPermissions(this PermissionPolicyRole role){ }
        private static void AddDentistPermissions(this PermissionPolicyRole role){ }
        private static void AddNursePermissions(this PermissionPolicyRole role){ }
        private static void AddMidwifePermissions(this PermissionPolicyRole role){ }
        private static void AddPharmacistPermissions(this PermissionPolicyRole role){ }
        private static void AddLabTechnicianPermissions(this PermissionPolicyRole role){ }
        private static void AddRadiographerPermissions(this PermissionPolicyRole role){ }
        private static void AddReceptionistPermissions(this PermissionPolicyRole role){ }
        private static void AddCashierPermissions(this PermissionPolicyRole role){ }
        private static void AddAccountantPermissions(this PermissionPolicyRole role){ }
        private static void AddInventoryManagerPermissions(this PermissionPolicyRole role){ }
        private static void AddHRPermissions(this PermissionPolicyRole role){ }
        private static void AddITPermissions(this PermissionPolicyRole role){ }

        private static void AddMailMergePermission(this PermissionPolicyRole role,Expression<Func<RichTextMailMergeData, bool>> lambda){
            role.AddTypePermission<RichTextMailMergeData>(FullAccess, Deny);
            role.AddObjectPermissionFromLambda(Read, lambda, Allow);
        }

        private static void AddReportPermission(this PermissionPolicyRole role,Expression<Func<ReportDataV2, bool>> lambda){
            role.AddTypePermission<ReportDataV2>(FullAccess, Deny);
            role.AddObjectPermissionFromLambda(Read, lambda, Allow);
        }

        private static IEnumerable<string> AddNavigationAccess(this IEnumerable<string> source, PermissionPolicyRole role,string rootItem="Default")
            => source.Do(navigationId => role.AddNavigationPermission($"Application/NavigationItems/Items/{rootItem}/Items/{navigationId}", Allow));

        private static IEnumerable<Type> AddCRUDAccess(this IEnumerable<Type> source,PermissionPolicyRole role,SecurityPermissionState? state=Allow)
            => source.AddAccess(role,CRUDAccess,state);

        private static IEnumerable<Type> AddReadAccess(this IEnumerable<Type> source,PermissionPolicyRole role,SecurityPermissionState? state=Allow)
            => source.AddAccess(role,Read,state);

        private static IEnumerable<Type> AddAccess(this IEnumerable<Type> source, PermissionPolicyRole role,string operation,SecurityPermissionState? state=Allow)
            => source.Do(type => role.AddTypePermission(type, operation, state));

        public static PermissionPolicyRole EnsureDefaultRole(this IObjectSpace objectSpace)
            => objectSpace.EnsureRole(DefaultRoleName, defaultRole => {
                defaultRole.AddObjectPermissionFromLambda<ApplicationUser>(Read, cm => cm.Oid == (Guid)CurrentUserId(), Allow);
                defaultRole.AddNavigationPermission($"Application/NavigationItems/Items/Default/Items/{UserListView}", Allow);
                defaultRole.AddNavigationPermission($"Application/NavigationItems/Items/Default/Items/{WelcomeDetailView}", Allow);
                defaultRole.AddMemberPermissionFromLambda<ApplicationUser>(Write, "ChangePasswordOnFirstLogon", cm => cm.Oid == (Guid)CurrentUserId(), Allow);
                defaultRole.AddMemberPermissionFromLambda<ApplicationUser>(Write, "StoredPassword", cm => cm.Oid == (Guid)CurrentUserId(), Allow);
                defaultRole.AddTypePermissionsRecursively<PermissionPolicyRole>(Read, Deny);
                defaultRole.AddTypePermissionsRecursively<ModelDifference>(ReadWriteAccess, Allow);
                defaultRole.AddTypePermissionsRecursively<ModelDifferenceAspect>(ReadWriteAccess, Allow);
                defaultRole.AddTypePermissionsRecursively<ModelDifference>(Create, Allow);
                defaultRole.AddTypePermissionsRecursively<ModelDifferenceAspect>(Create, Allow);
                defaultRole.AddTypePermissionsRecursively<ViewFilter>(CRUDAccess, Allow);
            });

        public static ApplicationUser EnsureUser(this IObjectSpace objectSpace,string userName,Action<ApplicationUser> configure=null)
            => objectSpace.EnsureObject<ApplicationUser>(u => u.UserName == userName, user => {
                user.UserName = userName;
                configure?.Invoke(user);
                objectSpace.CommitChanges();
                ((ISecurityUserWithLoginInfo)user).CreateUserLoginInfo(SecurityDefaults.PasswordAuthentication,
                    objectSpace.GetKeyValueAsString(user));
            });

        public static PermissionPolicyRole FindRole(this IObjectSpace objectSpace, ClinicRole clinicRole){
            var roleName = clinicRole.ToString();
            return objectSpace.GetObjectsQuery<PermissionPolicyRole>().First(role => role.Name == roleName);
        }
    }
}
