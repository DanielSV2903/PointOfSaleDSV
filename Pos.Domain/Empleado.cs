namespace PointOfSale.Pos.Domain
{
    public class Empleado
    {
        private int codEmpleado;
        private String nombreEmpleado;
        private String apellidosEmpleado;
        private String nombreUsuario;
        private String contraseña;
        private Rol rol;
        public Empleado()
        {

        }
        public Empleado(int codEmpleado, string nombreEmpleado, string apellidosEmpleado, string nombreUsuario, string contraseña, Rol rol)
        {
            this.CodEmpleado = codEmpleado;
            this.NombreEmpleado = nombreEmpleado;
            this.ApellidosEmpleado = apellidosEmpleado;
            this.NombreUsuario = nombreUsuario;
            this.Contraseña = contraseña;
            this.Rol = rol;
        }

        public int CodEmpleado { get => codEmpleado; set => codEmpleado = value; }
        public string NombreEmpleado { get => nombreEmpleado; set => nombreEmpleado = value; }
        public string ApellidosEmpleado { get => apellidosEmpleado; set => apellidosEmpleado = value; }
        public string NombreUsuario { get => nombreUsuario; set => nombreUsuario = value; }
        public string Contraseña { get => contraseña; set => contraseña = value; }
        public Rol Rol { get => rol; set => rol = value; }
    }
}
