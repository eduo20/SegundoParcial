namespace SegundoParcial.Models
{
    public class Mago : DatosGenerales
    {
        private int puntosMagia = 1;

        public enum TipoMagia
        {
            Fuego,
            Hielo,
            Oscuridad
        }
            public TipoMagia MagiasTodas { get; set; }
        

        public int PuntosMagia { get => puntosMagia; set => puntosMagia = value < 1 ? 1 : value; }
    }
}
