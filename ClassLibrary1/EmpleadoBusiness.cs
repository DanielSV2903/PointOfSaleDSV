using PointOfSale.Pos.Domain;
using Pos.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.Business
{
    public class EmpleadoBusiness
    {
        private EmpleadoData empleadoData;
        public EmpleadoBusiness(string connectionString)
        {
            empleadoData = new EmpleadoData(connectionString);
        }

        public async Task<IEnumerable<Empleado>> GetEmpleados()
        {
            return await empleadoData.GetEmpleados();
        }
    }
}
