using Microsoft.Data.SqlClient;
using PointOfSale.Pos.Domain;
using Pos.Data;

namespace Pos.Tests.Pos.Data
{
    public class VentaDataTest
    {
        private string connectionString;


        [SetUp]
        public void Setup()
        {
            this.connectionString = "Data Source=163.178.173.130;Initial Catalog=IF0009_ PointOfSaleC4J816;" +
      "Persist Security Info=True;User ID=Lenguajes;Password=lenguajesparaiso2025;Trust Server Certificate=True";
            var ventaData = new VentaData(connectionString);
        }

       

        [Test]
        public async Task EliminarVentaTest() 
        {
            //Arrange
            var codVenta = poblarDatos(connectionString);
            var ventaData = new VentaData(connectionString);
            bool deleted = false;
            //Act
            deleted = await ventaData.Eliminar(codVenta);
            //Assert
            Assert.That(deleted, Is.True);

        }
        /*Este metodo funciona como un seeder, hice que devuelva el codigo de la venta
         * para asi siempre borrar la venta que se acaba de insertar y no una que ya existia en la base de datos,
        */
        private int poblarDatos(string connectionString)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand("INSERT INTO Venta (fecha_venta, total_venta, cod_cliente, cod_vendedor) OUTPUT INSERTED.cod_venta VALUES ('2024-06-01', 100.00, 100, 1)", connection);
                return (int)command.ExecuteScalar();
            }
        }
    }
}
