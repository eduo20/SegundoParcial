using System.Text.Json;
using SegundoParcial.Models;
namespace SegundoParcial.Services
{
    public class PersonajesServices
    {
        private readonly string _datosPersonajes = "DatosPersonajes.json";

        public Listas ObtenerTodasLasListas()
        {
            if (!File.Exists(_datosPersonajes))
            {
                return new Listas(); 
            }
            try
            {
                var json = File.ReadAllText(_datosPersonajes);
            
                return JsonSerializer.Deserialize<Listas>(json) ?? new Listas();
            }
            catch
            {
                return new Listas();
            }
        }

        public void GuardarGuerrero(Guerrerocs guerrero)
        {
            Listas listas = ObtenerTodasLasListas();
            listas.ListaGuerreros.Add(guerrero);

            string json = JsonSerializer.Serialize(listas, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_datosPersonajes, json);
        }

        public void GuardarMago(Mago mago)
        {
            Listas listas = ObtenerTodasLasListas();
            listas.ListaMagos.Add(mago);
            string json = JsonSerializer.Serialize(listas, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_datosPersonajes, json);
        }

        public void GuardarArquero(Arqueros arquero)
        {
            Listas listas = ObtenerTodasLasListas();
            listas.ListaArqueros.Add(arquero);
            string json = JsonSerializer.Serialize(listas, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_datosPersonajes, json);
        }
    } 
}
