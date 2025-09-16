namespace MascotaVirtualMVC.Models
{
    public static class EstadoMascota
    {
        public static int Felicidad { get; set; } = 50; // valor inicial

        public static string Estado
        {
            get
            {
                if (Felicidad < 20) return "Triste 😢";
                if (Felicidad < 90) return "Feliz 🙂";
                return "Súper feliz 😍";
            }
        }

        public static void AjustarFelicidad(int cambio)
        {
            Felicidad += cambio;
            if (Felicidad > 100) Felicidad = 100;
            if (Felicidad < 0) Felicidad = 0;
        }
    }
}
