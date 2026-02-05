using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using PresistenceDomain.Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresistenceDomain.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base (options)
        {
            
        }

        public DbSet<ServicePlan> ServicePlans { get; set; }
        public DbSet <Timesheet> Timesheets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var servicePlans = new List<ServicePlan>();
            var timeSheets = new List<Timesheet>();
            var timeSheetIdRef = 1;

            //Data seeding for Service Plan
            for (int servicePlan = 1; servicePlan <= 10; servicePlan++)
            {
                servicePlans.Add(new()
                {
                    Id = servicePlan,
                    DatePurchase = DateOnly.FromDateTime(DateTime.Now.AddDays(16 - servicePlan))
                });
            }

            //Data seeding for Timesheets
            for (int servicePlanId = 1; servicePlanId <= 10; servicePlanId++)
            {
                for (int i = 1; i <= 5; i++)
                {
                    timeSheets.Add(new Timesheet
                    {
                        Id = timeSheetIdRef++,
                        ServicePlanId = servicePlanId,
                        Description = $"Timesheet {i} for ServicePlan {servicePlanId}",
                        StartDate = DateTime.Now.AddHours(-(6 - i)),
                        EndDate = DateTime.Now.AddHours(-(5 - i))
                    });
                }
            }

            modelBuilder.Entity<ServicePlan>().HasData(servicePlans);
            modelBuilder.Entity<Timesheet>().HasData(timeSheets);

            modelBuilder.Entity<Timesheet>()
                .HasOne(s => s.ServicePlan)
                .WithMany(t => t.Timesheets)
                .HasForeignKey(s => s.ServicePlanId);
        }
    }
}
