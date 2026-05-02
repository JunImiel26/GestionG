using GestionG.Application.DTOs.Detalle;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GestionG.Application.DTOs.Gasto
{
    internal class GastoCrearDTo
    {
        [Required(ErrorMessage = "El usuario es requerido.")]
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "Debe enviar al menos un detalle.")]
        [MinLength(1, ErrorMessage = "Debe existir al menos un detalle.")]
        public List<DetalleCrearDTo> Detalles { get; set; } = new();
    }
}
