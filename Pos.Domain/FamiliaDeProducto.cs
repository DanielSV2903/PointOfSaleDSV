namespace PointOfSale.Pos.Domain
{
    public class FamiliaDeProducto
    {
        private int codFamilia;
        private String nombreFamilia;

        public FamiliaDeProducto()
        {

        }
        public FamiliaDeProducto(int codFamilia, string nombreFamilia)
        {
            this.CodFamilia = codFamilia;
            this.NombreFamilia = nombreFamilia;
        }

        public int CodFamilia { get => codFamilia; set => codFamilia = value; }
        public string NombreFamilia { get => nombreFamilia; set => nombreFamilia = value; }
    }
}
