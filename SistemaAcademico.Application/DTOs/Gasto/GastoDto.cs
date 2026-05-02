using GestionG.Application.DTOs.Detalle;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionG.Application.DTOs.Gasto
{
    internal class GastoDto
    {
        public int IdGasto { get; set; }
        public DateTime Fecha { get; set; }
        public decimal TotalGeneral { get; set; }

        public List<DetalleDto> Detalles { get; set; } = new();

    }
}
