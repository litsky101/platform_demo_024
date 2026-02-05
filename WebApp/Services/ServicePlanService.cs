using Microsoft.EntityFrameworkCore;
using PresistenceDomain.Data;
using PresistenceDomain.Entities;
using WebApp.Models;

namespace WebApp.Services
{
    public class ServicePlanService : IServicePlanService
    {
        private readonly AppDbContext _context;

        public ServicePlanService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<ServicePlanViewModel>> GetAllAsync()
        {
            var servicePlans = await _context.ServicePlans
                .AsNoTracking()
                .Select(p => new ServicePlanViewModel
                {
                    Id = p.Id,
                    DatePurchase = p.DatePurchase,
                    TimeSheetCount = _context.Timesheets.Count(t => t.ServicePlanId == p.Id)
                }).ToListAsync();
                

            return servicePlans;
        }

        public async Task<bool> SaveAsync(ServicePlanViewModel servicePlan)
        {
            var servicePlanModel = new ServicePlan
            {
                DatePurchase = servicePlan.DatePurchase
            };

            await _context.AddAsync(servicePlanModel);
            
            var result = await _context.SaveChangesAsync();

            return result > 0;
        }
    }
}
