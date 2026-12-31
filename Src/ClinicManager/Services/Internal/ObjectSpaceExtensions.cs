using System.Linq.Expressions;
using DevExpress.Data.Linq;
using DevExpress.Data.Linq.Helpers;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Xpo;
using DevExpress.ExpressApp.Security;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Xpo;
using Type = System.Type;

namespace ClinicManager.Services.Internal{
    internal static class ObjectSpaceExtensions{
        public static TUser CurrentUser<TUser>(this IObjectSpace objectSpace) where TUser:ISecurityUser 
            => objectSpace.GetObjectByKey<TUser>(objectSpace.ServiceProvider.GetRequiredService<ISecurityStrategyBase>().UserId);

          
        public static T EnsureObject<T>(this IObjectSpace objectSpace,
            Expression<Func<T, bool>> criteriaExpression = null, Action<T> initialize = null, Action<T> update = null,
            bool inTransaction = false) where T : class{
            var o = objectSpace.FirstOrDefault(criteriaExpression??(arg =>true) ,inTransaction);
            if (o != null) {
                update?.Invoke(o);
                return o;
            }
            var ensureObject = objectSpace.CreateObject<T>();
            initialize?.Invoke(ensureObject);
            update?.Invoke(ensureObject);
            return ensureObject;
        }
        
        public static RichTextMailMergeData NewMailMergeData(this IObjectSpace objectSpace, string name ,Type dataType,byte[] bytes ){
            var richTextMailMergeData = objectSpace.CreateObject<RichTextMailMergeData>();
            richTextMailMergeData.Name = name;
            richTextMailMergeData.Template = bytes;
            richTextMailMergeData.DataType = dataType;
            return richTextMailMergeData;
        }
        
        public static LinqServerModeSource NewEntityServerModeSource(
    this XPObjectSpace objectSpace, Type objectType, string criteria)
    => new(){
        ElementType = objectType,
        KeyExpression = objectSpace.TypesInfo.FindTypeInfo(objectType).KeyMember.Name,
        QueryableSource = objectSpace.Query(objectType, criteria)
    };

        public static IQueryable Query(
    this IObjectSpace objectSpace, Type objectType, string criteria){
    var queryable = (IQueryable)typeof(IObjectSpace)
        .GetMethod(nameof(IObjectSpace.GetObjectsQuery))!
        .MakeGenericMethod(objectType)
        .Invoke(objectSpace, [false])!;
    return criteria != null
        ? queryable.AppendWhere(new CriteriaToExpressionConverter(),
            objectSpace.ParseCriteria(criteria))
        : queryable;
}
        
        public static IEnumerable<IObjectSpace> YieldAll(this IObjectSpace objectSpace)
            => objectSpace is not CompositeObjectSpace compositeObjectSpace ? objectSpace.YieldItem()
                : objectSpace.YieldItem().Concat(compositeObjectSpace.AdditionalObjectSpaces);
        
        public static bool Any<T>(this IObjectSpace objectSpace,Expression<Func<T, bool>> expression=null) 
            => objectSpace.GetObjectsQuery<T>().Any(expression??(arg =>true));
        
        public static T FindObject<T>(this IObjectSpace objectSpace, Expression<Func<T,bool>> expression,bool inTransaction=false) 
            => objectSpace.GetObjectsQuery<T>(inTransaction).FirstOrDefault(expression);

        public static RichTextMailMergeData MailMergeData(this IObjectSpace space,string name) 
            => space.FindObject<RichTextMailMergeData>(data => data.Name==name);
    }
}