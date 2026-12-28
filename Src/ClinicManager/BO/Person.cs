using System;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;

namespace ClinicManager.BO
{
    [XafDefaultProperty(nameof(FullName))]
    public abstract class Person : Party
    {
        public Person(Session s) : base(s) { }

        string firstName, lastName, phone, email, address;
        DateTime birthDate;
        Gender gender;
        [Column(2, Size = 50)]
        [RuleRequiredField, DetailViewLayout(LayoutColumnPosition.Left, "Personal", LayoutGroupType.SimpleEditorsGroup, 1)]
        public string FirstName { get => firstName; set => SetPropertyValue(nameof(FirstName), ref firstName, value); }

        [Column(1, Size = 50)]
        [RuleRequiredField, DetailViewLayout(LayoutColumnPosition.Left, "Personal", LayoutGroupType.SimpleEditorsGroup, 1)]
        public string LastName { get => lastName; set => SetPropertyValue(nameof(LastName), ref lastName, value); }

        [VisibleInDetailView(false)]
        [PersistentAlias("Concat([FirstName], ' ', [LastName])")]
        public string FullName => (string)EvaluateAlias(nameof(FullName));

        [DetailViewLayout(LayoutColumnPosition.Left, "Personal", LayoutGroupType.SimpleEditorsGroup, 1)]
        public DateTime BirthDate { get => birthDate; set => SetPropertyValue(nameof(BirthDate), ref birthDate, value); }

        [DetailViewLayout(LayoutColumnPosition.Left, "Personal", LayoutGroupType.SimpleEditorsGroup, 1)]
        public Gender Gender { get => gender; set => SetPropertyValue(nameof(Gender), ref gender, value); }

        [DetailViewLayout(LayoutColumnPosition.Right, "Contact", LayoutGroupType.SimpleEditorsGroup, 0)]
        public string Phone { get => phone; set => SetPropertyValue(nameof(Phone), ref phone, value); }

        [DetailViewLayout(LayoutColumnPosition.Right, "Contact", LayoutGroupType.SimpleEditorsGroup, 0)]
        public string Email { get => email; set => SetPropertyValue(nameof(Email), ref email, value); }

        [Size(250), DetailViewLayout(LayoutColumnPosition.Right, "Contact", LayoutGroupType.SimpleEditorsGroup, 0)]
        public string Address { get => address; set => SetPropertyValue(nameof(Address), ref address, value); }
    }    
}
