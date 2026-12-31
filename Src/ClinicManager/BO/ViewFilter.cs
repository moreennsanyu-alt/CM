using System.ComponentModel;
using System.Linq.Expressions;
using DevExpress.Data.Filtering;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.DC;
using DevExpress.ExpressApp.Editors;
using DevExpress.ExpressApp.SystemModule;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using ClinicManager.Attributes.Appearance;
using ClinicManager.Features.ViewFilters;
using ClinicManager.Services.Internal;
using EditorAliases = DevExpress.ExpressApp.Editors.EditorAliases;

namespace ClinicManager.BO{

    [XafDefaultProperty(nameof(Name))]
    [DeactivateAction(ListViewProcessCurrentObjectController.ListViewShowObjectActionId)]
    public class ViewFilter:BaseObject, IObjectSpaceLink{

        public ViewFilter(Session session) : base(session){ }

        private IObjectSpace _objectSpace;
        IObjectSpace IObjectSpaceLink.ObjectSpace{
            get => _objectSpace;
            set => _objectSpace = value;
        }

        private string _name;
        [RuleRequiredField][Size(100)]
        public string Name{
            get => _name;
            set => SetPropertyValue(nameof(Name), ref _name, value);
        }

        private string _dataTypeName;
        [Browsable(false)][Size(255)]
        public string DataTypeName{
            get => _dataTypeName;
            set{
                if (SetPropertyValue(nameof(DataTypeName), ref _dataTypeName, value) && !IsLoading){
                    OnChanged(nameof(DataType));
                }
            }
        }

        [NonPersistent, ImmediatePostData][Browsable(false)]
        [TypeConverter(typeof(LocalizedClassInfoTypeConverter))]
        public Type DataType{
            get => !String.IsNullOrWhiteSpace(DataTypeName) ? XafTypesInfo.Instance.FindTypeInfo(DataTypeName)?.Type : null;
            set => DataTypeName = value != null ? value.FullName : string.Empty;
        }

        private string _criteria;
        [CriteriaOptions(nameof(DataType))]
        [Size(SizeAttribute.Unlimited)]
        [EditorAlias(DevExpress.ExpressApp.Editors.EditorAliases.CriteriaPropertyEditor)]
        public string Criteria{
            get => _criteria;
            set => SetPropertyValue(nameof(Criteria), ref _criteria, value);
        }

        public int Count(CriteriaOperator criteria=null) => _objectSpace.GetObjectsCount(DataType, CriteriaOperator.And(criteria, CriteriaOperator.Parse(Criteria)));
        
        public void SetCriteria<T>(string criteria) where T : IViewFilter{
            DataType = typeof(T);
            Criteria = criteria;
        }

        public void SetCriteria<T>(Expression<Func<T, bool>> lambda) where T:IViewFilter
            => SetCriteria<T>(CriteriaOperator.FromLambda(lambda).ToString());
    }
}
