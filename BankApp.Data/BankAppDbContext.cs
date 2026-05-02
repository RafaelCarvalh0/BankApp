using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;

namespace BankApp.Data
{
    public class BankAppDbContextFactory : IDesignTimeDbContextFactory<BankAppDbContext>
    {
        public BankAppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<BankAppDbContext>();

            // Caminho do banco no ambiente local
            //var databasePath = Path.Combine(
            //    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            //    "bankapp.db3");

            //optionsBuilder.UseSqlite($"Filename={databasePath}");

            return new BankAppDbContext(optionsBuilder.Options);
        }
    }

    public class BankAppDbContext : DbContext
    {
        //public DbSet<BankApp.Core.Models.Version> Versions { get; set; }
        //public DbSet<Credential> Credential { get; set; }

        public BankAppDbContext(DbContextOptions<BankAppDbContext> options) : base(options)
        {
            //Database.MigrateAsync();
            //ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            // Caminho do banco de dados usando Environment.SpecialFolder.LocalApplicationData
            //var databasePath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "bankapp.db3");
            //optionsBuilder.UseSqlite($"Filename={databasePath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // FLUENT API
            // Desta forma evitamos o uso de atributos nas classes de modelo 
            // e podemos configurar o mapeamento de forma fluente sem poluir as classes com DataAnnotations.

            //modelBuilder.Entity<BankApp.Core.Models.Version>()
            //    .ToTable("Versions")
            //    .HasKey(v => v.Id);

            //modelBuilder.Entity<BankApp.Core.Models.Credential>()
            //    .Ignore(C => C.ListaFuncoes) // Ignora a propriedade ListaFuncoes, pois não é uma propriedade simples
            //    .ToTable("Credentials")
            //    .HasKey(v => v.Id);


            //modelBuilder.Entity<Credential>(entity =>
            //{
            //    entity.ToTable("Credentials");
            //    entity.HasKey(c => c.Id);

            //    // Salva a lista de funções como uma string JSON
            //    var converter = new ValueConverter<List<Credential.ListaFuncoesDTO>, string>(
            //        v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
            //        v => JsonSerializer.Deserialize<List<Credential.ListaFuncoesDTO>>(v, (JsonSerializerOptions)null));

            //    entity.Property(c => c.ListaFuncoes)
            //          .HasConversion(converter);
            //    //.HasColumnType("TEXT")
            //    //.IsRequired(false); // ou true se você quiser forçar;
            //});

            //modelBuilder.Entity<Product>()
            //.ToTable("Products")
            //.HasOne(p => p.Category)
            //.WithMany(c => c.Products)
            //.HasForeignKey(p => p.CategoryId);

            //modelBuilder.Entity<Category>()
            //    .ToTable("Categories")
            //    .HasKey(x => x.Id);
        }
    }
}
