using Microsoft.Data.SqlClient;
using PointOfSale.Pos.Domain;


namespace Pos.Data
{
    public class EmpleadoData
    {
        private readonly string connectionString;

        public EmpleadoData(string connectionString)
        {
            this.connectionString = connectionString;
        }
        public async Task<IEnumerable<Empleado>> GetEmpleados()
        {
            var empleados = new List<Empleado>();

            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                var command = new SqlCommand("SELECT * FROM Empleados", connection);
                var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    var empleado = new Empleado
                    {
                        CodEmpleado = reader.GetInt32(0),
                        NombreEmpleado = reader.GetString(1),
                        ApellidosEmpleado = reader.GetString(2),
                        NombreUsuario = reader.GetString(3),
                        Contraseña = reader.GetString(4),
                        Rol = new Rol
                        {
                            CodRol = reader.GetInt32(5),
                            NombreRol = reader.GetString(6)
                        }
                    };
                    empleados.Add(empleado);
                }
            }


            return empleados;

        }//GetEmpleados
    }
}
