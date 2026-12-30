using System;
using DevExpress.ExpressApp.DC;

namespace ClinicManager.BO;

[DomainLogic(typeof(Person))]
public class PersonLogic
{
    public static int? Get_Age(Person person)
    {
        if (person.Birthday is not DateTime birthday) return null;
        var today = DateTime.Today;
        var age = today.Year - birthday.Year;
        return birthday.Date > today.AddYears(-age) ? age - 1 : age;
    }
}
