namespace MascotaVirtualMVC.Models
{
    public class Mascota
    {
        public string Nombre { get; set; }
        public int Felicidad { get; private set; }

        public Mascota(string nombre)
        {
            Nombre = nombre;
            Felicidad = 50; // valor inicial
        }

        public void Comer()
        {
            Felicidad += 20;
            if (Felicidad > 100) Felicidad = 100;
        }

        public void Jugar()
        {
            Felicidad += 10;
            if (Felicidad > 100) Felicidad = 100;
        }

        public void Ignorar()
        {
            Felicidad -= 20;
            if (Felicidad < 0) Felicidad = 0;
        }

        public void BajarFelicidad()
        {
            Felicidad -= 1;
            if (Felicidad < 0) Felicidad = 0;
        }

        public string Estado()
        {
            if (Felicidad >= 90)
                return "¡Súper Feliz! 😄";
            else if (Felicidad >= 20)
                return "Feliz 🙂";
            else
                return "Triste 😢";
        }
    }
}
