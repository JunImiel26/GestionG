public class Categoria
{
    public int IdCat { get; set; }
    public string Nombre { get; set; } = null!;

    public ICollection<Detalle> Detalles { get; set; } = null!;

}
