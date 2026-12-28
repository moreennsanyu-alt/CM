namespace ClinicManager.Features.Employees;

public class EmployeeDetailLayoutController : CustomizeWinLayoutControllerBase<Employee>
{
    protected override void CustomizeLayoutItem(IModelWinLayoutItem layoutItem)
    {
        base.CustomizeLayoutItem(layoutItem);

        if (layoutItem.PropertyName == nameof(Employee.FirstName) || layoutItem.Id == nameof(Employee.FirstName))
        {
            layoutItem.CaptionLocation = Locations.Top;
        }
    }
}
