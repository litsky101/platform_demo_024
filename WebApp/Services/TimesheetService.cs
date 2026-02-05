using Microsoft.EntityFrameworkCore;
using PresistenceDomain.Data;
using PresistenceDomain.Entities;
using WebApp.Models;

namespace WebApp.Services
{
    public class TimesheetService : ITimesheetService
    {
        private readonly AppDbContext _context;
        public TimesheetService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// This function will get Timesheet in the database.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IEnumerable<TimesheetViewModel>> GetById(int id)
        {
            var timesheet = await _context.Timesheets.AsNoTracking()
                .Where(t => t.ServicePlanId == id)
                .Select(tm => new TimesheetViewModel
                {
                    ServicePlanId = tm.ServicePlanId,
                    Id = tm.Id,
                    Description = tm.Description,
                    StartDate = tm.StartDate,
                    EndDate = tm.EndDate
                }).ToListAsync();

            return timesheet;
        }

        /// <summary>
        /// This function will save Timesheet data in the database
        /// </summary>
        /// <param name="timesheet"></param>
        /// <returns></returns>
        public async Task<bool> SaveAsync(TimesheetViewModel timesheet)
        {
            var timeSheet = new Timesheet
            {
                ServicePlanId = timesheet.ServicePlanId,
                Description = timesheet.Description,
                StartDate = timesheet.StartDate,
                EndDate = timesheet.EndDate
            };

            await _context.AddAsync(timeSheet);

            var result = await _context.SaveChangesAsync();

            return result > 0;
        }
    }
}
