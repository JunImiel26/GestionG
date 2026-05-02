using GestionG.Application.DTOs.Detalle;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GestionG.Application.DTOs.Gasto
{
    internal class GastoActualizarDTo
    {
        [Required(ErrorMessage = "El ID del gasto es requerido.")]
        public int IdGasto { get; set; }

        [Required(ErrorMessage = "La fecha es requerida.")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "Debe enviar al menos un detalle.")]
        [MinLength(1, ErrorMessage = "Debe existir al menos un detalle.")]
        public List<DetalleActualizarDTo> Detalles { get; set; } = new();
    }
}
