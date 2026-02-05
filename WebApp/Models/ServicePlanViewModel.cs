using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.Models
{
    public class ServicePlanViewModel
    {
        public int Id { get; set; }
        public DateOnly DatePurchase { get; set; }
        public int TimeSheetCount { get; set; }
    }
}
