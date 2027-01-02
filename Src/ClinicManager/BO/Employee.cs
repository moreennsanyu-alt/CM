using System;
using DevExpress.ExpressApp.Model;
using DevExpress.Persistent.Base;
using DevExpress.Persistent.BaseImpl;
using DevExpress.Persistent.Validation;
using DevExpress.Xpo;

namespace ClinicManager.BO
{
    [DefaultClassOptions]
    [OpenInModalWindow]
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

        ApplicationUser user;

public ApplicationUser User
{
    get => user;
    set
    {
        if (user == value) return;
        var previous = user;
        user = value;
        if (IsLoading) return;
        if (previous != null && previous.Employee == this) previous.Employee = null;
        if (user != null) user.Employee = this;
        OnChanged(nameof(User));
    }
}
        [RuleRequiredField, RuleUniqueValue]
        [DetailViewLayout(LayoutColumnPosition.Right, "Employment", LayoutGroupType.SimpleEditorsGroup, 1)]
        public string EmployeeNo { get => employeeNo; set => SetPropertyValue(nameof(EmployeeNo), ref employeeNo, value); }

        [DetailViewLayout(LayoutColumnPosition.Left, "Employment", LayoutGroupType.SimpleEditorsGroup, 1)]
        public string JobTitle { get => jobTitle; set => SetPropertyValue(nameof(JobTitle), ref jobTitle, value); }

        [DetailViewLayout(LayoutColumnPosition.Left, "Employment", LayoutGroupType.SimpleEditorsGroup, 1)]
        public string Department { get => department; set => SetPropertyValue(nameof(Department), ref department, value); }

        [DetailViewLayout(LayoutColumnPosition.Left, "Employment", LayoutGroupType.SimpleEditorsGroup, 1)]
        public DateTime HireDate { get => hireDate; set => SetPropertyValue(nameof(HireDate), ref hireDate, value); }

        [DetailViewLayout(LayoutColumnPosition.Right, "Employment", LayoutGroupType.SimpleEditorsGroup, 1)]
        public bool IsActive { get => isActive; set => SetPropertyValue(nameof(IsActive), ref isActive, value); }

        [DetailViewLayout(LayoutColumnPosition.Left, "Status", LayoutGroupType.SimpleEditorsGroup, 2)]
        public decimal Salary { get => salary; set => SetPropertyValue(nameof(Salary), ref salary, value); }

        [Size(SizeAttribute.Unlimited), ModelDefault("RowCount", "6")]
        [DetailViewLayout("Notes", LayoutGroupType.TabbedGroup, 10)]
        public string Notes { get => notes; set => SetPropertyValue(nameof(Notes), ref notes, value); }
    }
}
