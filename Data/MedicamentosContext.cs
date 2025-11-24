using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GestionMedicamentos.Models;

namespace GestionMedicamentos.Data
{
    public class MedicamentosContext : DbContext 
    {
        public MedicamentosContext(DbContextOptions<MedicamentosContext> options) : base(options) { }

        public DbSet<RegistrarNM> Medicamentos { get; set; }
        public DbSet<ConsultarDisponibilidad> DisponibilidadMedicamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RegistrarNM>()
                .Property(x => x.Precio)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<RegistrarNM>()
                .Property(x => x.FechaVencimiento)
                .HasColumnType("date");

            modelBuilder.Entity<ConsultarDisponibilidad>() 
                .Property(x => x.Precio)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<ConsultarDisponibilidad>()
                .Property(x => x.FechaVencimiento)
                .HasColumnType("date");
        }
    }
}