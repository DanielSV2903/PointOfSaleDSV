namespace PointOfSale.Pos.Domain
{
    public class ItemVenta
    {
        private int cantidadProducto;
        private float precioUnitario;
        private float subtotal;
        private Producto producto;
        public ItemVenta()
        {

        }

        public ItemVenta(int cantidadProducto, float precioUnitario, float subtotal, Producto producto)
        {
            this.CantidadProducto = cantidadProducto;
            this.PrecioUnitario = precioUnitario;
            this.Subtotal = subtotal;
            this.Producto = producto;
        }

        public int CantidadProducto { get => cantidadProducto; set => cantidadProducto = value; }
        public float PrecioUnitario { get => precioUnitario; set => precioUnitario = value; }
        public float Subtotal { get => subtotal; set => subtotal = value; }
        public Producto Producto { get => producto; set => producto = value; }
    }
}
