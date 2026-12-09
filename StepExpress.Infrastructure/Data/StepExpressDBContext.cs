using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Infrastructure.Data
{
    public  class StepExpressDBContext : DbContext
    {
        public StepExpressDBContext(DbContextOptions<StepExpressDBContext> options) : base(options)
        {
        }
        public DbSet<StepExpress.Domain.Models.Entities.Driver> Drivers { get; set; }
        public DbSet<StepExpress.Domain.Models.Entities.Truck> Trucks { get; set; }
        public DbSet<StepExpress.Domain.Models.Entities.Route> Routes { get; set; }



    }
}
