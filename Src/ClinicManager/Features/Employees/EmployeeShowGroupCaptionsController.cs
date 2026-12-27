namespace ClinicManager.Features.Employees
{
    public class EmployeeShowGroupCaptionsController : AutoShowGroupCaptionControllerBase
    {
        public EmployeeShowGroupCaptionsController()
            : base("ContactDetails", "BillingAddress", "ShippingAddress")
        {
            // Optional: scope this controller to a specific business object
            TargetObjectType = typeof(Employee);
        }
    }
}
