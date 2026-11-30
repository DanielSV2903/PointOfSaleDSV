namespace PointOfSale.Pos.Domain
{
    public class Cliente
    {
        private int codCliente;
        private String nombreCliente;
        private String apellidosCliente;
        private String telefono;

        public Cliente()
        {

        }
        public Cliente(int codCliente, string nombreCliente, string apellidosCliente, string telefono)
        {
            this.CodCliente = codCliente;
            this.NombreCliente = nombreCliente;
            this.ApellidosCliente = apellidosCliente;
            this.Telefono = telefono;
        }

        public int CodCliente { get => codCliente; set => codCliente = value; }
        public string NombreCliente { get => nombreCliente; set => nombreCliente = value; }
        public string ApellidosCliente { get => apellidosCliente; set => apellidosCliente = value; }
        public string Telefono { get => telefono; set => telefono = value; }
    }
}
