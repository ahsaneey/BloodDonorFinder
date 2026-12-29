using System;
using System.Collections.Generic;
using System.Text;
using DonationService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DonationService.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }
        public DbSet<BloodRequest> BloodRequests => Set<BloodRequest>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<BloodRequest>()
                .HasKey(request => request.RequestId);
        }
    }
}
