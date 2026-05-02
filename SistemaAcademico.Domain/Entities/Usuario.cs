
using Microsoft.AspNetCore.Identity;



public class Usuario : IdentityUser
{

    public string Nombre { get; set; } = null!;
 
    public bool Estado { get; set; }
 

    public ICollection<Gasto> Gastos { get; set; } = null!;
}
