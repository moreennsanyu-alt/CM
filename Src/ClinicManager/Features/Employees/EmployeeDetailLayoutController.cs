namespace ClinicManager.Features.Employees;
using Locations = DevExpress.Persistent.Base.Locations;

public class EmployeeDetailLayoutController : CustomizeWinLayoutControllerBase<Employee>
{
    protected override void CustomizeLayoutItem(IModelWinLayoutItem layoutItem)
    {
        base.CustomizeLayoutItem(layoutItem);

      //  if (IsProperty(layoutItem, nameof(Employee.FirstName)))
//{
         //   layoutItem.CaptionLocation = Locations.Top;
    //}
    }
}
