using PresistenceDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApp.Models;

namespace WebApp.Services
{
    public interface IServicePlanService
    {
        Task<IEnumerable<ServicePlanViewModel>> GetAllAsync();

        Task<bool> SaveAsync(ServicePlanViewModel servicePlan);
    }
}
