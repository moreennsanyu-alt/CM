using DevExpress.Persistent.Validation;

namespace ClinicManager.Attributes.Validation{
    public class UrlAttribute:RuleRegularExpressionAttribute{
        public UrlAttribute() : base("^(http(s)?://)?([\\w-]+\\.)+[\\w-]+(/[\\w- ;,./?%&=]*)?$"){
        }
    }
}