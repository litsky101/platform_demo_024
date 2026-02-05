using PresistenceDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebApp.Models;

namespace WebApp.Services
{
    public interface ITimesheetService
    {
        Task<IEnumerable<TimesheetViewModel>> GetById(int id);
        Task<bool> SaveAsync(TimesheetViewModel timesheet);
    }
}
