namespace PointOfSale.Pos.Domain
{
    public class Rol
    {
        private int codRol;
        private String nombreRol;
        public Rol()
        {

        }

        public Rol(int codRol, string nombreRol)
        {
            this.CodRol = codRol;
            this.NombreRol = nombreRol;
        }

        public int CodRol { get => codRol; set => codRol = value; }
        public string NombreRol { get => nombreRol; set => nombreRol = value; }
    }
}