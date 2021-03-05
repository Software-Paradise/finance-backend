using FinancesApi.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FinancesApi.Models.Accounting;

namespace FinancesApi.Data
{
    public class Context : IdentityDbContext<AplicationUser>
    {
        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        public DbSet<Accountant> Accountant { get; set; }
        public DbSet<AccountingAccount> AccountingAcount { get; set; }
        public DbSet<BranchOffice> BranchOffice { get; set; }
        public DbSet<Commerce> commerce { get; set; }
        public DbSet<City> City { get; set; }
        public DbSet<Client> Client { get; set; }
        public DbSet<Coin> Coin { get; set; }
        public DbSet<Company> Company { get; set; }
        public DbSet<CounterPart> CounterPart { get; set; }
        public DbSet<Country> Country { get; set; }
        public DbSet<Document> Document { get; set; }
        public DbSet<Provider> Provider { get; set; }
        public DbSet<Region> Region { get; set; }
        public DbSet<Registry> Registry { get; set; }
        public DbSet<Rucs> Rucs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            /*Todos los campos Id en mis tablas son llave primaria (p.ClrType == typeof(int) )*/
            foreach (var property in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.Name.StartsWith("Id")))
            {
                property.IsKey();
            }

            /*Configuro como quiero que se relacionen mis tablas en todas mis llaves foraneas*/

            //modelBuilder.Entity<Company>()
            //    .HasMany(c => c.Commerces)
            //    .WithOne(c => c.Company);

            modelBuilder.Entity<Commerce>()
                .HasOne(c => c.Company)
                .WithMany(c => c.Commerces);

            //modelBuilder.Entity<Commerce>()
            //    .HasMany(c => c.AccountingAcounts)
            //    .WithOne(c => c.Commerce);

            modelBuilder.Entity<AccountingAccount>()
                .HasOne(c => c.Commerce)
                .WithMany(c => c.AccountingAcounts);

            //modelBuilder.Entity<AccountingAccount>()
            //    .HasMany(c => c.Childrens)
            //    .WithOne(c => c.FatherAccount)
            //    .HasConstraintName("Parents");

            modelBuilder.Entity<AccountingAccount>()
                .HasOne(c => c.FatherAccount)
                .WithMany(c => c.Childrens)
                .HasConstraintName("Sons");

            //modelBuilder.Entity<Company>()
            //    .HasMany(c => c.Rucs)
            //    .WithOne(c => c.Company);

            modelBuilder.Entity<Rucs>()
                .HasOne(c => c.Company)
                .WithMany(c => c.Rucs);

            //modelBuilder.Entity<Rucs>()
            //    .HasMany(c=> c.BranchOffices)
            //    .WithOne(c=> c.Rucs);

            modelBuilder.Entity<BranchOffice>()
                .HasOne(c => c.Rucs)
                .WithMany(c => c.BranchOffices);

            //modelBuilder.Entity<Country>()
            //    .HasMany(c => c.Regions)
            //    .WithOne(c => c.Country);

            modelBuilder.Entity<Region>()
                .HasOne(c => c.Country)
                .WithMany(c => c.Regions);

            //modelBuilder.Entity<Region>()
            //    .HasMany(c => c.Cities)
            //    .WithOne(c => c.Region);

            modelBuilder.Entity<City>()
                .HasOne(c => c.Region)
                .WithMany(c => c.Cities);

            //modelBuilder.Entity<City>()
            //    .HasMany(c => c.BranchOffices)
            //    .WithOne(c => c.City);

            modelBuilder.Entity<BranchOffice>()
                .HasOne(c => c.City)
                .WithMany(c => c.BranchOffices);

            //modelBuilder.Entity<AccountingAccount>()
            //    .HasMany(c => c.Documents)
            //    .WithOne(c => c.AccountingAccount);

            modelBuilder.Entity<Document>()
                .HasOne(c => c.AccountingAccount)
                .WithMany(c => c.Documents);

            //modelBuilder.Entity<AccountingAccount>()
            //    .HasMany(c => c.Credits)
            //    .WithOne(c => c.AccountCredit);

            //modelBuilder.Entity<AccountingAccount>()
            //    .HasMany(c => c.Debits)
            //    .WithOne(c => c.AccountDebit);

            modelBuilder.Entity<CounterPart>()
                .HasOne(c => c.AccountCredit)
                .WithMany(c => c.Credits)
                .HasForeignKey(c => c.AccountCreditId)
                .HasConstraintName("Credits");

            modelBuilder.Entity<CounterPart>()
                .HasOne(c => c.AccountDebit)
                .WithMany(c => c.Debits)
                .HasForeignKey(c => c.AccountDebitId)
                .HasConstraintName("Debits");

            //modelBuilder.Entity<Document>()
            //    .HasMany(c => c.Registries)
            //    .WithOne(c => c.Document);

            modelBuilder.Entity<Registry>()
                .HasOne(c => c.Document)
                .WithMany(c => c.Registries);


            modelBuilder.Entity<Registry>()
                .HasOne(c => c.Account)
                .WithMany(c => c.Registries);

            //modelBuilder.Entity<BranchOffice>()
            //    .HasMany(c => c.Registries)
            //    .WithOne(c => c.BranchOffice);

            modelBuilder.Entity<Registry>()
                .HasOne(c => c.BranchOffice)
                .WithMany(c => c.Registries);

            //modelBuilder.Entity<Coin>()
            //    .HasMany(c => c.Registries)
            //    .WithOne(c => c.Coin);

            modelBuilder.Entity<Registry>()
                .HasOne(c => c.Coin)
                .WithMany(c => c.Registries);

            //modelBuilder.Entity<Client>()
            //    .HasMany(c => c.Registries)
            //    .WithOne(c => c.Client);

            modelBuilder.Entity<Registry>()
                .HasOne(c => c.Client)
                .WithMany(c => c.Registries);

            //modelBuilder.Entity<Provider>()
            //    .HasMany(c => c.Registries)
            //    .WithOne(c => c.Provider);

            modelBuilder.Entity<Registry>()
                .HasOne(c => c.Provider)
                .WithMany(c => c.Registries);

            //modelBuilder.Entity<AccountingAccount>()
            //    .HasMany(c => c.Providers)
            //    .WithOne(c => c.FatherAccount);

            //modelBuilder.Entity<Accountant>()
            //    .HasMany(c => c.Registries)
            //    .WithOne(c => c.Accountant);

            modelBuilder.Entity<Registry>()
                .HasOne(c => c.Accountant)
                .WithMany(c => c.Registries);
        }


        public DbSet<FinancesApi.Models.Accounting.PaymentRequest> PaymentRequest { get; set; }

    }
}
