namespace ClinicManager.Features.Employees;

public class EmployeeDetailLayoutController : CustomizeLayoutControllerBase<Employee>
{
    protected override void CustomizeLayoutItem(IModelLayoutItem layoutItem)
    {
        base.CustomizeLayoutItem(layoutItem);

        // Matches by property name or layout item Id
        if (layoutItem.PropertyName == nameof(Employee.FirstName) || layoutItem.Id == nameof(Employee.FirstName))
        {
            layoutItem.CaptionLocation = Locations.Top;
        }
    }
}
