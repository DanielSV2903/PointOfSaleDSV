namespace PointOfSale.Pos.Domain
{
    public class UnidadMedida
    {
        private int codMedida;
        private String nombreMedida;

        public UnidadMedida()
        {

        }
        public UnidadMedida(int codMedida, string nombreMedida)
        {
            this.CodMedida = codMedida;
            this.NombreMedida = nombreMedida;
        }

        public int CodMedida { get => codMedida; set => codMedida = value; }
        public string NombreMedida { get => nombreMedida; set => nombreMedida = value; }
    }
}
