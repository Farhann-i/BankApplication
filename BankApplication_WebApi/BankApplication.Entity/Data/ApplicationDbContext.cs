using BankApplication.Entity.Enums;
using BankApplication.Entity.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApplication.Entity.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        private readonly IHttpContextAccessor? _httpContextAccessor;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options,
            IHttpContextAccessor? httpContextAccessor = null)
            : base(options)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<CustomerApplication> CustomerApplications { get; set; }
        public DbSet<AccountType> AccountTypes { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        private string? GetCurrentUserId()
        {
            return _httpContextAccessor?.HttpContext?.User?.FindFirst("UserId")?.Value
                ?? _httpContextAccessor?.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        }

        public override int SaveChanges()
        {
            UpdateAuditFields();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateAuditFields();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateAuditFields()
        {
            var currentUserId = GetCurrentUserId();

            var baseEntityEntries = ChangeTracker.Entries<BaseEntity>()
                .Where(e => e.State == EntityState.Added ||
                           e.State == EntityState.Modified ||
                           e.State == EntityState.Deleted);

            foreach (var entry in baseEntityEntries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.AddedOn = DateTime.Now;
                        entry.Entity.AddedBy = currentUserId;
                        entry.Entity.IsDeleted = false; // ⭐ ENSURE FALSE on creation
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedOn = DateTime.Now;
                        entry.Entity.UpdatedBy = currentUserId;
                        break;

                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        entry.Entity.RemovedOn = DateTime.Now;
                        entry.Entity.RemovedBy = currentUserId;
                        break;
                }
            }

            var userEntries = ChangeTracker.Entries<ApplicationUser>()
                .Where(e => e.State == EntityState.Added ||
                           e.State == EntityState.Modified ||
                           e.State == EntityState.Deleted);

            foreach (var entry in userEntries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.AddedOn = DateTime.Now;
                        entry.Entity.AddedBy = currentUserId;
                        entry.Entity.IsDeleted = false; // ⭐ ENSURE FALSE
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedOn = DateTime.Now;
                        entry.Entity.UpdatedBy = currentUserId;
                        break;

                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        entry.Entity.RemovedOn = DateTime.Now;
                        entry.Entity.RemovedBy = currentUserId;
                        break;
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ⭐ Query filters for soft delete - ALL UNCOMMENTED
            builder.Entity<Customer>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Employee>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<CustomerApplication>().HasQueryFilter(e => !e.IsDeleted); // ⭐ FIXED
            builder.Entity<Account>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Transaction>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<ApplicationUser>().HasQueryFilter(e => !e.IsDeleted);

            // Customer configuration
            builder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.CustomerID);
                entity.Property(c => c.CustomerID)
                      .ValueGeneratedNever();

                entity.HasOne(c => c.ApplicationUser)
                    .WithMany()
                    .HasForeignKey(c => c.ApplicationUserID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.AuthorizedByUser)
                    .WithMany()
                    .HasForeignKey(c => c.AuthorizedBy)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasIndex(c => c.ApplicationUserID).IsUnique();
                entity.HasIndex(c => c.ContactNumber).IsUnique().HasFilter("[IsDeleted]=0");
                entity.HasIndex(c => c.AadharNumber).IsUnique().HasFilter("[IsDeleted]=0");
                entity.HasIndex(c => c.PanCardNumber).IsUnique().HasFilter("[IsDeleted]=0");
            });

            // Employee configuration
            builder.Entity<Employee>(entity =>
            {
                entity.HasOne(e => e.ApplicationUser)
                    .WithMany()
                    .HasForeignKey(e => e.ApplicationUserID)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // CustomerApplication configuration
            builder.Entity<CustomerApplication>(entity =>
            {
                entity.ToTable("tblCustomerApplications");

                entity.HasOne(ca => ca.AccountType)
                    .WithMany()
                    .HasForeignKey(ca => ca.AccountTypeID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(ca => ca.AuthorizedByUser)
                    .WithMany()
                    .HasForeignKey(ca => ca.AuthorizedBy)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(a => a.ContactNumber);
                entity.HasIndex(a => a.AadharNumber);
                entity.HasIndex(a => a.PanCardNumber);
                entity.HasIndex(a => a.AuthorizedBy);
            });

            // AccountType configuration
            builder.Entity<AccountType>(entity =>
            {
                entity.Property(at => at.InterestRate)
                      .HasPrecision(5, 2);
            });

            // Account configuration
            builder.Entity<Account>(entity =>
            {
                entity.HasOne(a => a.Customer)
                    .WithMany(c => c.BankAccounts)
                    .HasForeignKey(a => a.CustomerID)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(a => a.AccountType)
                    .WithMany(at => at.Accounts)
                    .HasForeignKey(a => a.AccountTypeID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.Property(a => a.Balance)
                      .HasPrecision(18, 2);
            });

            // Transaction configuration
            builder.Entity<Transaction>(entity =>
            {
                entity.HasOne(t => t.Account)
                    .WithMany(a => a.TransactionHistory)
                    .HasForeignKey(t => t.AccountID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.BeneficiaryAccount)
                    .WithMany()
                    .HasForeignKey(t => t.BeneficiaryAccountID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(t => t.ProcessedByUser)
                    .WithMany()
                    .HasForeignKey(t => t.ProcessedBy)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.Property(t => t.Amount)
                      .HasPrecision(18, 2);
            });

            SeedData(builder);
        }

        private void SeedData(ModelBuilder builder)
        {
            var adminId = Guid.NewGuid().ToString();
            var adminUser = new ApplicationUser
            {
                Id = adminId,
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@kakanadbank.com",
                NormalizedEmail = "ADMIN@KAKANADBANK.COM",
                EmailConfirmed = true,
                FullName = "System Administrator",
                IsActive = true,
                IsDeleted = false,
                SecurityStamp = Guid.NewGuid().ToString(),
                AddedOn = DateTime.Now,
                AddedBy = "System"
            };

            var hasher = new PasswordHasher<ApplicationUser>();
            adminUser.PasswordHash = hasher.HashPassword(adminUser, "Admin@123");

            builder.Entity<ApplicationUser>().HasData(adminUser);

            var adminRoleId = Guid.NewGuid().ToString();
            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Id = adminRoleId,
                Name = "Admin",
                NormalizedName = "ADMIN"
            });

            var managerRoleId = Guid.NewGuid().ToString();
            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Id = managerRoleId,
                Name = "Manager",
                NormalizedName = "MANAGER"
            });

            var customerRoleId = Guid.NewGuid().ToString();
            builder.Entity<IdentityRole>().HasData(new IdentityRole
            {
                Id = customerRoleId,
                Name = "Customer",
                NormalizedName = "CUSTOMER"
            });

            builder.Entity<IdentityUserRole<string>>().HasData(new IdentityUserRole<string>
            {
                RoleId = adminRoleId,
                UserId = adminId
            });

            builder.Entity<AccountType>().HasData(
                new AccountType
                {
                    AccountTypeID = 1,
                    TypeName = "Savings Account",
                    Description = "Standard savings account with interest",
                    InterestRate = 4.0m,
                    Category = AccountCategory.Savings,
                    IsDeleted = false
                },
                new AccountType
                {
                    AccountTypeID = 2,
                    TypeName = "Current Account",
                    Description = "Business current account",
                    InterestRate = 0.0m,
                    Category = AccountCategory.Current,
                    IsDeleted = false
                },
                new AccountType
                {
                    AccountTypeID = 3,
                    TypeName = "Fixed Deposit",
                    Description = "Fixed deposit account with higher interest",
                    InterestRate = 6.5m,
                    Category = AccountCategory.FixedDeposit,
                    IsDeleted = false
                }
            );
        }
    }
}
