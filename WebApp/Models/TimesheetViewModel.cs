using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class TimesheetViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please select a Service Plan.")]
        public int ServicePlanId { get; set; }

        public IEnumerable<SelectListItem> ServicePlans { get; set; } = new List<SelectListItem>();

        [MinLength(5, ErrorMessage = "Minimum Description {1} characters.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Start Date is required.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "End Date is required.")]
        public DateTime EndDate { get; set; }
    }
}
