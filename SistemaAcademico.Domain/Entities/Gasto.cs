

    public class Gasto
    {
        public int IdGasto { get; set; }
        public decimal TotalGeneral { get; set; }
        public DateOnly Fecha { get; private set; } = DateOnly.FromDateTime(DateTime.Now);

        public int IdUsuario { get; set; }
        public required Usuario Usuario { get; set; }

        public ICollection<Detalle> Detalles { get; set; } = null!;
    }

