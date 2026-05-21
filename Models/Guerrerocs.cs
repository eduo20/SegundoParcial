namespace SegundoParcial.Models
{
    public class Guerrerocs : DatosGenerales
    {
        private int _defensa = 1;
        public enum TipoArma
        {
            Espada,
            Hacha,
            Martillo,
            Lanza
        }

            public TipoArma ArmasTodas {  get; set; }


        public int DefensaFisica { get => _defensa; set => _defensa = value < 1 ? 1 : (value > 100 ? 100 : value); }
    }

   
}
