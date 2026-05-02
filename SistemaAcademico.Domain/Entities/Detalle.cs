
    public class Detalle
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public string Descripcion { get; set; } = null!;

        public int IdGasto { get; set; }
        public Gasto Gasto { get; set; } = null!;

        public int IdCat { get; set; }
        public Categoria Categoria { get; set; } = null!;
    }
