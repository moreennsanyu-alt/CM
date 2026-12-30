using System;
using DevExpress.ExpressApp.DC;
using DevExpress.Persistent.Base;

namespace ClinicManager.BO;

[DomainComponent]
[DefaultClassOptions]
public interface Person : Party
{
    string Title { get; set; }
    string FirstName { get; set; }
    string MiddleName { get; set; }
    string LastName { get; set; }
    DateTime? Birthday { get; set; }
    int? Age { get; }
}
