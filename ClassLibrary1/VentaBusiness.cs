using Pos.Data;

namespace ClassLibrary1
{
    public class VentaBusiness
    {
        private VentaData ventaData;

        public VentaBusiness(string connectionString)
        {
            ventaData = new VentaData(connectionString);
        }

        public async Task EliminarVenta(int codVenta)
        {
            if (codVenta <= 0)
            {
                throw new ArgumentException("El código de venta debe ser mayor que cero.", nameof(codVenta));
            }       
            if (await ventaData.Eliminar(codVenta) == null)
            {
                throw new InvalidOperationException("La operación de eliminación no se pudo completar.");
            }
            await ventaData.Eliminar(codVenta);
        }

    }
}
