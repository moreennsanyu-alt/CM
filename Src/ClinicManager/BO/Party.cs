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
    public enum Gender { Unspecified, Male, Female }
    public enum BloodGroup { Unknown, APos, ANeg, BPos, BNeg, ABPos, ABNeg, OPos, ONeg }

    public abstract class Party : BaseObject
    {
        protected Party(Session s) : base(s) { }

        byte[] photo;
        [Size(SizeAttribute.Unlimited)]
        [ImageEditor(ListViewImageEditorCustomHeight = 40, DetailViewImageEditorFixedHeight = 160)]
        [DetailViewLayout(L.Left, "Photo", G.SimpleEditorsGroup, 0)]
        public byte[] Photo { get => photo; set => SetPropertyValue(nameof(Photo), ref photo, value); }
    }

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

    [DefaultClassOptions]
    public class Patient : Person
    {
        public Patient(Session s) : base(s) { }

        string patientNo, allergies, emergencyName, emergencyPhone, insurer, policyNo, history;
        BloodGroup bloodGroup;

        [RuleRequiredField, RuleUniqueValue]
        [DetailViewLayout(L.Right, "Medical", G.SimpleEditorsGroup, 1)]
        public string PatientNo { get => patientNo; set => SetPropertyValue(nameof(PatientNo), ref patientNo, value); }

        [DetailViewLayout(L.Right, "Medical", G.SimpleEditorsGroup, 1)]
        public BloodGroup BloodGroup { get => bloodGroup; set => SetPropertyValue(nameof(BloodGroup), ref bloodGroup, value); }

        [Size(500), DetailViewLayout(L.Right, "Medical", G.SimpleEditorsGroup, 1)]
        public string Allergies { get => allergies; set => SetPropertyValue(nameof(Allergies), ref allergies, value); }

        [DetailViewLayout(L.Left, "Emergency Contact", G.SimpleEditorsGroup, 2)]
        public string EmergencyName { get => emergencyName; set => SetPropertyValue(nameof(EmergencyName), ref emergencyName, value); }

        [DetailViewLayout(L.Left, "Emergency Contact", G.SimpleEditorsGroup, 2)]
        public string EmergencyPhone { get => emergencyPhone; set => SetPropertyValue(nameof(EmergencyPhone), ref emergencyPhone, value); }

        [DetailViewLayout(L.Right, "Insurance", G.SimpleEditorsGroup, 2)]
        public string Insurer { get => insurer; set => SetPropertyValue(nameof(Insurer), ref insurer, value); }

        [DetailViewLayout(L.Right, "Insurance", G.SimpleEditorsGroup, 2)]
        public string PolicyNo { get => policyNo; set => SetPropertyValue(nameof(PolicyNo), ref policyNo, value); }

        [Size(SizeAttribute.Unlimited), ModelDefault("RowCount", "6")]
        [DetailViewLayout("Medical History", G.TabbedGroup, 10)]
        public string MedicalHistory { get => history; set => SetPropertyValue(nameof(MedicalHistory), ref history, value); }
    }

    [DefaultClassOptions]
    public class Employee : Person
    {
        public Employee(Session s) : base(s) { }

        string employeeNo, jobTitle, department, notes;
        DateTime hireDate;
        decimal salary;
        bool isActive;

        public override void AfterConstruction()
        {
            base.AfterConstruction();
            IsActive = true;
            HireDate = DateTime.Today;
        }

        [RuleRequiredField, RuleUniqueValue]
        [DetailViewLayout(L.Right, "Employment", G.SimpleEditorsGroup, 1)]
        public string EmployeeNo { get => employeeNo; set => SetPropertyValue(nameof(EmployeeNo), ref employeeNo, value); }

        [DetailViewLayout(L.Right, "Employment", G.SimpleEditorsGroup, 1)]
        public string JobTitle { get => jobTitle; set => SetPropertyValue(nameof(JobTitle), ref jobTitle, value); }

        [DetailViewLayout(L.Right, "Employment", G.SimpleEditorsGroup, 1)]
        public string Department { get => department; set => SetPropertyValue(nameof(Department), ref department, value); }

        [DetailViewLayout(L.Left, "Status", G.SimpleEditorsGroup, 2)]
        public DateTime HireDate { get => hireDate; set => SetPropertyValue(nameof(HireDate), ref hireDate, value); }

        [DetailViewLayout(L.Left, "Status", G.SimpleEditorsGroup, 2)]
        public bool IsActive { get => isActive; set => SetPropertyValue(nameof(IsActive), ref isActive, value); }

        [DetailViewLayout(L.Left, "Status", G.SimpleEditorsGroup, 2)]
        public decimal Salary { get => salary; set => SetPropertyValue(nameof(Salary), ref salary, value); }

        [Size(SizeAttribute.Unlimited), ModelDefault("RowCount", "6")]
        [DetailViewLayout("Notes", G.TabbedGroup, 10)]
        public string Notes { get => notes; set => SetPropertyValue(nameof(Notes), ref notes, value); }
    }
}
