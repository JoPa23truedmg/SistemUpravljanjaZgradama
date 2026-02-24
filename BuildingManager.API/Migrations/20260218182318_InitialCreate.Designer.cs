
using System;
using BuildingManager.API.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace BuildingManager.API.Migrations
{
    [DbContext(typeof(DataContext))]
    [Migration("20260218182318_InitialCreate")]
    partial class InitialCreate
    {
        
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.3")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("BuildingManager.Shared.Models.Korisnik", b =>
                {
                    b.Property<int>("IdKorisnika")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdKorisnika"));

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Ime")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Lozinka")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Prezime")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Uloga")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("IdKorisnika");

                    b.ToTable("Korisnici");
                });

            modelBuilder.Entity("BuildingManager.Shared.Models.Stan", b =>
                {
                    b.Property<int>("IdStana")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdStana"));

                    b.Property<int>("BrojSoba")
                        .HasColumnType("int");

                    b.Property<int>("IdZgrade")
                        .HasColumnType("int");

                    b.Property<string>("OznakaStana")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<double>("PovrsinaM2")
                        .HasColumnType("float");

                    b.Property<int>("Sprat")
                        .HasColumnType("int");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("IdStana");

                    b.ToTable("Stanovi");
                });

            modelBuilder.Entity("BuildingManager.Shared.Models.Stanar", b =>
                {
                    b.Property<int>("IdStanara")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdStanara"));

                    b.Property<string>("AdresaPrebivalista")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Email")
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Ime")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Jmbg")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Prezime")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Telefon")
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("IdStanara");

                    b.ToTable("Stanari");
                });

            modelBuilder.Entity("BuildingManager.Shared.Models.Ugovor", b =>
                {
                    b.Property<int>("IdUgovora")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdUgovora"));

                    b.Property<DateTime>("DatumPocetka")
                        .HasColumnType("datetime2");

                    b.Property<DateTime?>("DatumZavrsetka")
                        .HasColumnType("datetime2");

                    b.Property<decimal>("Depozit")
                        .HasColumnType("decimal(18,2)");

                    b.Property<int>("IdStana")
                        .HasColumnType("int");

                    b.Property<int>("IdStanara")
                        .HasColumnType("int");

                    b.Property<decimal>("MesecnaNaknada")
                        .HasColumnType("decimal(18,2)");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("IdUgovora");

                    b.ToTable("Ugovori");
                });

            modelBuilder.Entity("BuildingManager.Shared.Models.Uplata", b =>
                {
                    b.Property<int>("IdUplate")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdUplate"));

                    b.Property<DateTime>("DatumUplate")
                        .HasColumnType("datetime2");

                    b.Property<int>("IdUgovora")
                        .HasColumnType("int");

                    b.Property<decimal>("Iznos")
                        .HasColumnType("decimal(18,2)");

                    b.Property<string>("NacinPlacanja")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Svrha")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("IdUplate");

                    b.ToTable("Uplate");
                });

            modelBuilder.Entity("BuildingManager.Shared.Models.Zgrada", b =>
                {
                    b.Property<int>("IdZgrade")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("IdZgrade"));

                    b.Property<string>("Adresa")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<int>("BrojSpratova")
                        .HasColumnType("int");

                    b.Property<int>("GodinaIzgradnje")
                        .HasColumnType("int");

                    b.Property<string>("Naziv")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("TipZgrade")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.HasKey("IdZgrade");

                    b.ToTable("Zgrade");
                });
#pragma warning restore 612, 618
        }
    }
}
