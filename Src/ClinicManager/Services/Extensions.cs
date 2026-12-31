using System.Linq.Expressions;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Actions;
using ClinicManager.BO;
using ClinicManager.Features.MasterDetail;
using ClinicManager.Services.Internal;

namespace ClinicManager.Services{
    public static class Extensions{

        public static IEnumerable<IUserControl> FilterUserControl(this DetailView view, LambdaExpression expression) 
            => view.UserControl().YieldItem().WhereNotDefault()
                .Where(control => control.ObjectType == expression.Parameters.First().Type)
                .Do(control => control.SetCriteria(expression)).ToArray();
        
        public static T UseCurrentEmployee<T>(this ActionBase action, Func<Employee, T> withEmployee){
    var view = action.View();
    var objectSpace = view?.ObjectSpace
        ?? action.Application.CreateObjectSpace(typeof(ApplicationUser));
    try{
        var user = objectSpace.GetObjectByKey<ApplicationUser>(action.Application.Security.UserId);
        return withEmployee(user.Employee);
    }
    finally{
        if (view == null) objectSpace.Dispose();
    }
}
        public static T UseCurrentUser<T>(this ActionBase action, Func<ApplicationUser, T> withUser){
    var view = action.View();
    var objectSpace = view?.ObjectSpace
        ?? action.Application.CreateObjectSpace(typeof(ApplicationUser));
    try{
        var user = objectSpace.GetObjectByKey<ApplicationUser>(action.Application.Security.UserId);
        return withUser(user);
    }
    finally{
        if (view == null) objectSpace.Dispose();
    }
        }


        public static ApplicationUser CurrentUser(this IObjectSpace objectSpace) 
            => objectSpace.CurrentUser<ApplicationUser>();
    }
}
