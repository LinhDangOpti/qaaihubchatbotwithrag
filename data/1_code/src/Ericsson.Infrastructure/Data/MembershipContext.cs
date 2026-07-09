using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Ericsson.Core.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ericsson.Infrastructure.Data
{
    public class MembershipContext : DbContext
    {
        public MembershipContext(DbContextOptions<MembershipContext> options) : base(options)
        {
        }

        public DbSet<Core.Models.Entities.Application> Applications { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<Roles> Roles { get; set; }

        public DbSet<Profiles> Profiles { get; set; }

        public DbSet<MembershipEntity> Memberships { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UsersInRoles>()
                .HasKey(c => new { c.UserId, c.RoleId });

            modelBuilder.Entity<User>()
                .HasMany(c => c.Roles).WithMany(m => m.Users)
                .UsingEntity<UsersInRoles>(

                    r => r.HasOne<Roles>().WithMany().HasForeignKey(e => e.RoleId),
                        l => l.HasOne<User>().WithMany().HasForeignKey(e => e.UserId));
        }

      

        
    }
}