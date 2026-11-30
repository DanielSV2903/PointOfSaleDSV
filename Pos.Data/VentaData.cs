using Microsoft.Data.SqlClient;
using PointOfSale.Pos.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.Data
{
    public class VentaData
    {
        private readonly string connectionString;

        public VentaData(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public async Task<bool> Eliminar(int codVenta)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var command = new SqlCommand("DELETE FROM Venta WHERE cod_venta = @CodVenta", connection, transaction);
                        command.Parameters.AddWithValue("@CodVenta", codVenta);
                        var rowsAffected = await command.ExecuteNonQueryAsync();
                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        return false;
                        throw;
                    }
                   
                }
            }
        }
    }
}
