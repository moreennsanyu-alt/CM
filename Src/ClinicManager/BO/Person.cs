using System;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;
using L = DevExpress.Persistent.Base.LayoutColumnPosition;
using G = DevExpress.Persistent.Base.LayoutGroupType;

namespace ClinicManager.BO
{
    [DefaultClassOptions, XafDefaultProperty(nameof(FullName))]
    public class Person : Party
    {
        public Person(Session s) : base(s) { }

        string firstName, lastName, phone, email, address;
        DateTime birthDate;
        Gender gender;

        [RuleRequiredField, DetailViewLayout(L.Left, "Personal", G.SimpleEditorsGroup, 1)]
        public string FirstName { get => firstName; set => SetPropertyValue(nameof(FirstName), ref firstName, value); }

        [RuleRequiredField, DetailViewLayout(L.Left, "Personal", G.SimpleEditorsGroup, 1)]
        public string LastName { get => lastName; set => SetPropertyValue(nameof(LastName), ref lastName, value); }

        [VisibleInDetailView(false)]
        [PersistentAlias("Concat([FirstName], ' ', [LastName])")]
        public string FullName => (string)EvaluateAlias(nameof(FullName));

        [DetailViewLayout(L.Left, "Personal", G.SimpleEditorsGroup, 1)]
        public DateTime BirthDate { get => birthDate; set => SetPropertyValue(nameof(BirthDate), ref birthDate, value); }

        [DetailViewLayout(L.Left, "Personal", G.SimpleEditorsGroup, 1)]
        public Gender Gender { get => gender; set => SetPropertyValue(nameof(Gender), ref gender, value); }

        [DetailViewLayout(L.Right, "Contact", G.SimpleEditorsGroup, 0)]
        public string Phone { get => phone; set => SetPropertyValue(nameof(Phone), ref phone, value); }

        [DetailViewLayout(L.Right, "Contact", G.SimpleEditorsGroup, 0)]
        public string Email { get => email; set => SetPropertyValue(nameof(Email), ref email, value); }

        [Size(250), DetailViewLayout(L.Right, "Contact", G.SimpleEditorsGroup, 0)]
        public string Address { get => address; set => SetPropertyValue(nameof(Address), ref address, value); }
    }    
}
