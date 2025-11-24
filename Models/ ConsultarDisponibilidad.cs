using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestionMedicamentos.Models
{
    public class  ConsultarDisponibilidad
    {
        public int Id { get; set; }
        public string? Nombre { get; set; } 
        public string? Codigo { get; set; }
        public int CantidadDisponible { get; set; } 
        public string? Proveedor { get; set; }
        public decimal Precio { get; set; } 
        public DateTime FechaVencimiento { get; set; } 
        public string? Descripcion { get; set; } 
    }
}