using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using GestionMedicamentos.Data;  
using GestionMedicamentos.Models;  
using Microsoft.EntityFrameworkCore;

namespace GestionMedicamentos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConsultarApiController : ControllerBase  
    {
        private readonly MedicamentosContext _dBConexion;

        public ConsultarApiController(MedicamentosContext dBConexion)
        {
            _dBConexion = dBConexion;
        }

        // GET: api/ConsultarApi/Disponibilidad
        [HttpGet("Disponibilidad")]
        public async Task<ActionResult<IEnumerable<ConsultarDisponibilidad>>> GetAllDisponibilidad()
        {
            var disponibilidad = await _dBConexion.Medicamentos
                .Select(m => new ConsultarDisponibilidad
                {
                    Id = m.Id,
                    Nombre = m.Nombre,
                    Codigo = m.Codigo,
                    CantidadDisponible = m.Cantidad,
                    Proveedor = m.Proveedor,
                    Precio = m.Precio,
                    FechaVencimiento = m.FechaVencimiento,
                    Descripcion = m.Descripcion
                })
                .ToListAsync();

            if (!disponibilidad.Any())
            {
                return NotFound("No hay medicamentos disponibles.");
            }

            return Ok(disponibilidad);
        }

        // GET: api/ConsultarApi/Disponibilidad/{nombre}
        [HttpGet("Disponibilidad/{nombre}")]
        public async Task<ActionResult<ConsultarDisponibilidad>> GetDisponibilidad(string nombre)
        {
            var medicamento = await _dBConexion.Medicamentos
                .Where(m => m.Nombre == nombre || (m.Codigo != null && m.Codigo == nombre))
                .Select(m => new ConsultarDisponibilidad
                {
                    Id = m.Id,
                    Nombre = m.Nombre,
                    Codigo = m.Codigo,
                    CantidadDisponible = m.Cantidad,
                    Proveedor = m.Proveedor,
                    Precio = m.Precio,
                    FechaVencimiento = m.FechaVencimiento,
                    Descripcion = m.Descripcion
                })
                .FirstOrDefaultAsync();

            if (medicamento == null)
            {
                return NotFound("Medicamento no encontrado.");
            }

            return Ok(medicamento);
        }
    }
}