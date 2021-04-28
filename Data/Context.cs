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

        //commerce

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Family> Families { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Kardex> Kardices { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<SubGroup> SubGroups { get; set; }

        //branchOfficeXCoin

        public DbSet<BranchOfficeXCoin> BranchOfficeXCoins { get; set; }

        //Roles controladores
   
        public DbSet<Permissions> Permissions { get; set; }
        public DbSet<Endpoint> Endpoints { get; set; }
        public DbSet<Controller> Controllers { get; set; }
        public DbSet<Request> Requests { get; set; }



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

            modelBuilder.Entity<Commerce>()
                .HasOne(c => c.Company)
                .WithMany(c => c.Commerces);

            //modelBuilder.Entity<AccountingAccount>()
            //    .HasOne(c => c.Commerce)
            //    .WithMany(c => c.AccountingAcounts);

            modelBuilder.Entity<AccountingAccount>()
                .HasOne(c => c.FatherAccount)
                .WithMany(c => c.Childrens)
                .HasConstraintName("Sons");

            modelBuilder.Entity<Rucs>()
                .HasOne(c => c.Company)
                .WithMany(c => c.Rucs);

            //modelBuilder.Entity<BranchOffice>()
            //    .HasOne(c => c.Rucs)
            //    .WithMany(c => c.BranchOffices);

            modelBuilder.Entity<Region>()
                .HasOne(c => c.Country)
                .WithMany(c => c.Regions);

            modelBuilder.Entity<City>()
                .HasOne(c => c.Region)
                .WithMany(c => c.Cities);


            modelBuilder.Entity<BranchOffice>()
                .HasOne(c => c.City)
                .WithMany(c => c.BranchOffices);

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


            modelBuilder.Entity<Registry>()
                .HasOne(c => c.Document)
                .WithMany(c => c.Registries);


            modelBuilder.Entity<Registry>()
                .HasOne(c => c.Account)
                .WithMany(c => c.Registries);


            modelBuilder.Entity<Registry>()
                .HasOne(c => c.BranchOffice)
                .WithMany(c => c.Registries);


            modelBuilder.Entity<Registry>()
                .HasOne(c => c.Client)
                .WithMany(c => c.Registries);


            modelBuilder.Entity<Registry>()
                .HasOne(c => c.Provider)
                .WithMany(c => c.Registries);


            modelBuilder.Entity<Registry>()
                .HasOne(c => c.Accountant)
                .WithMany(c => c.Registries);

            //Commerce

            modelBuilder.Entity<Item>()
                .HasOne(c => c.Brand)
                .WithMany(c => c.Items);

            modelBuilder.Entity<Item>()
                .HasOne(c => c.Product)
                .WithMany(c => c.Items);

            modelBuilder.Entity<SubGroup>()
                .HasOne(c => c.Groups)
                .WithMany(c => c.SubGroups);

            modelBuilder.Entity<Family>()
                .HasOne(c => c.SubGroups)
                .WithMany(c => c.Families);

            modelBuilder.Entity<Product>()
                .HasOne(c => c.Family)
                .WithMany(c => c.Products);

            //branchofficeXCoin

            modelBuilder.Entity<BranchOfficeXCoin>()
                .HasOne(c => c.Coin)
                .WithMany(c => c.BranchOfficeXCoins);

            modelBuilder.Entity<BranchOfficeXCoin>()
                .HasOne(c => c.BranchOffice)
                .WithMany(c => c.BranchOfficeXCoins);

            //ROles de controlador

            modelBuilder.Entity<Permissions>()
                .HasOne(c => c.Roles)
                .WithMany(c=> c.permissions);

            modelBuilder.Entity<Permissions>()
                .HasOne(c => c.Endpoint)
                .WithMany(c => c.Permissions);

            modelBuilder.Entity<Endpoint>()
                .HasOne(c => c.Request)
                .WithMany(c => c.Endpoints);

            modelBuilder.Entity<Endpoint>()
                .HasOne(c => c.Controllers)
                .WithMany(c => c.Endpoints);

            //Rucs

            modelBuilder.Entity<AccountingAccount>()
                .HasOne(c => c.Rucs)
                .WithMany(c => c.AccountingAccounts);


        }


        public DbSet<FinancesApi.Models.Accounting.PaymentRequest> PaymentRequest { get; set; }

    }
}
