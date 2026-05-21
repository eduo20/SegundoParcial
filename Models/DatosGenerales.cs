namespace SegundoParcial.Models
{
    public class DatosGenerales
    {
        private int _puntosVida = 1;
        private int _experiencia = 0;
        private int niv = 1;
        public string nombre { get; set; } = string.Empty;
        public int nivel { get => niv; set => niv = value < 1 ? 1 : (value > 99 ? 99 : value); }

        public int puntosVida {  get => _puntosVida; set => _puntosVida = value < 1 ? 1 : value; }


        public int experienciaJugador { get => _experiencia; set => _experiencia = value < 0 ? 0 : value; }  
    }

}
