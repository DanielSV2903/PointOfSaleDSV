namespace PointOfSale.Pos.Domain
{
    public class Venta
    {
        private int codVenta;
        private float totalVenta;
        private DateTime fechaVenta;
        private List<ItemVenta> itemesVenta;
        private Cliente cliente;
        private Empleado empleado;
        public Venta()
        {

        }

        public Venta(int codVenta, float totalVenta, DateTime fechaVenta, List<ItemVenta> itemesVenta, Cliente cliente, Empleado empleado)
        {
            this.CodVenta = codVenta;
            this.TotalVenta = totalVenta;
            this.FechaVenta = fechaVenta;
            this.ItemesVenta = itemesVenta;
            this.Cliente = cliente;
            this.Empleado = empleado;
        }

        public int CodVenta { get => codVenta; set => codVenta = value; }
        public float TotalVenta { get => totalVenta; set => totalVenta = value; }
        public DateTime FechaVenta { get => fechaVenta; set => fechaVenta = value; }
        public List<ItemVenta> ItemesVenta { get => itemesVenta; set => itemesVenta = value; }
        public Cliente Cliente { get => cliente; set => cliente = value; }
        public Empleado Empleado { get => empleado; set => empleado = value; }
    }
}
