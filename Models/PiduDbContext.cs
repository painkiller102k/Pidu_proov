using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace Pidu_proov.Models
{
    public class PiduDbContext : DbContext
    {
        public PiduDbContext() : base("PiduContext") { }

        public DbSet<Pyha> Pyhad { get; set; }
    }
}
