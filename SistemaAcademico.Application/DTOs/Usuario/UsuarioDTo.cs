using System;
using System.Collections.Generic;
using System.Text;

namespace GestionG.Application.DTOs.Usuario
{
    internal class UsuarioDTo
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Rol { get; set; } = null!;

    }
}
