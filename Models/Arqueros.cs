namespace SegundoParcial.Models
{
    public class Arqueros : DatosGenerales  
    {
        private int _precision = 0;

        public enum TipoArco
        {
            Compuesto,
            Largo,
            Recurvo,
            Ballesta
        }

        public TipoArco ArcosTodos { get; set; }
        
        public int Precision { get => _precision; set => _precision = value < 0 ? 0 : (value > 100 ? 100 : value); }

        }
}
