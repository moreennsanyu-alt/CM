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
