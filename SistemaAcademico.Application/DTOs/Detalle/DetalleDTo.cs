using System;
using System.Collections.Generic;
using System.Text;

namespace GestionG.Application.DTOs.Detalle
{
  public class DetalleDto
        {
            public int Id { get; set; }
            public decimal Monto { get; set; }
            public string Descripcion { get; set; } = null!;
            public string Categoria { get; set; } = null!;
        }
    
}
