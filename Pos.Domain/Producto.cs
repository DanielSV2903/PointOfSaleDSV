namespace PointOfSale.Pos.Domain
{
    public class Producto
    {
        private int codProducto;
        private String nombreProducto;
        private float precio;
        private int cantidadExistencia;
        private Boolean impuesto;
        private FamiliaDeProducto familia;
        private UnidadMedida unidadMedida;

        public Producto()
        {

        }

        public Producto(int codProducto, string nombreProducto, float precio,
            int cantidadExistencia, bool impuesto, FamiliaDeProducto familia, UnidadMedida unidadMedida)
        {
            this.codProducto = codProducto;
            this.nombreProducto = nombreProducto;
            this.precio = precio;
            this.cantidadExistencia = cantidadExistencia;
            this.impuesto = impuesto;
            this.Familia = familia;
            this.UnidadMedida = unidadMedida;
        }

        public int CodProducto { get => codProducto; set => codProducto = value; }
        public string NombreProducto { get => nombreProducto; set => nombreProducto = value; }
        public float Precio { get => precio; set => precio = value; }
        public int CantidadExistencia { get => cantidadExistencia; set => cantidadExistencia = value; }
        public bool Impuesto { get => impuesto; set => impuesto = value; }
        public FamiliaDeProducto Familia { get => familia; set => familia = value; }
        public UnidadMedida UnidadMedida { get => unidadMedida; set => unidadMedida = value; }
    }
}
