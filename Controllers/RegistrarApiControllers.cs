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
    public class RegistrarApiController : ControllerBase  
    {
        private readonly MedicamentosContext _dBConexion;

        public RegistrarApiController(MedicamentosContext dBConexion)
        {
            _dBConexion = dBConexion;
        }

        // GET: api/RegistrarApi/Listar
        [HttpGet("Listar")]
        public async Task<ActionResult<IEnumerable<RegistrarNM>>> GetMedicamentos()
        {
            var medicamentos = await _dBConexion.Medicamentos.ToListAsync();
            return Ok(medicamentos);
        }

        // GET: api/RegistrarApi/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<RegistrarNM>> GetMedicamentoById(int id)
        {
            var medicamento = await _dBConexion.Medicamentos.FindAsync(id);
            if (medicamento == null)
            {
                return NotFound("Medicamento no encontrado");
            }
            return Ok(medicamento);  // Asegúrate de envolver en Ok()
        }

        // POST: api/RegistrarApi
        [HttpPost]
        public async Task<ActionResult<RegistrarNM>> PostMedicamento(RegistrarNM medicamento)
        {
            _dBConexion.Medicamentos.Add(medicamento);
            await _dBConexion.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMedicamentoById), new { id = medicamento.Id }, medicamento);
        }

        // PUT: api/RegistrarApi/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMedicamento(int id, RegistrarNM medicamento)
        {
            if (id != medicamento.Id)
            {
                return BadRequest("El ID del medicamento no coincide.");
            }

            _dBConexion.Entry(medicamento).State = EntityState.Modified;
            try
            {
                await _dBConexion.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MedicamentoExists(id))
                {
                    return NotFound("Medicamento no encontrado.");
                }
                throw;  // Re-lanza la excepción si hay otra falla
            }

            return NoContent();
        }

        // DELETE: api/RegistrarApi/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMedicamento(int id)
        {
            var medicamento = await _dBConexion.Medicamentos.FindAsync(id);
            if (medicamento == null)
            {
                return NotFound("Medicamento no encontrado.");
            }

            _dBConexion.Medicamentos.Remove(medicamento);
            await _dBConexion.SaveChangesAsync();

            return NoContent();
        }

        private bool MedicamentoExists(int id)
        {
            return _dBConexion.Medicamentos.Any(e => e.Id == id);
        }
    }
}