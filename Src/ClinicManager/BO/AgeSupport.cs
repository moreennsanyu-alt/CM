using System;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;

namespace ClinicManager.BO;

[DomainComponent]
[NonPersistentDc]
public interface AgeSupport
{
    DateTime GetBaseYear();
    
    int? Age { get; }
}

[DomainLogic(typeof(Person))]
public class AgeSupportLogic
{
    public static int? Get_Age(AgeSupport instance)
    {
        if (instance.GetBaseYear() is not DateTime birthday) return null;
        var today = DateTime.Today;
        var age = today.Year - instance.GetBaseYear().Year;
        return birthday.Date > today.AddYears(-age) ? age - 1 : age;
    }
}
