using Microsoft.AspNetCore.Mvc;
using MascotaVirtualMVC.Models;
using System.Collections.Generic;

namespace MascotaVirtualMVC.Controllers
{
    public class JuegoController : Controller
    {
        // Juego Piedra, Papel o Tijera
        private static int rondasGanadas = 0;
        private static int rondasPerdidas = 0;
        private static int vidas = 3;

        // Minijuego Preguntas de Gatos
        private static int puntosActuales = 0;
        private static int preguntaActual = 0;

        private static readonly List<(string pregunta, string[] opciones, string correcta)> preguntasGatos =
            new List<(string, string[], string)>
        {
            ("¿Cuál es la raza de gato más grande del mundo?", 
                new string[] { "Maine Coon", "Persa", "Siames", "Bengala" }, "Maine Coon"),
            ("¿Cuántos músculos tiene un gato para mover sus orejas?", 
                new string[] { "32", "18", "28", "16" }, "32"),
            ("¿Qué significa cuando un gato amasa con sus patas?", 
                new string[] { "Felicidad", "Frustración", "Hambre", "Enojo" }, "Felicidad"),
            ("¿Cuál es el récord del gato más longevo?", 
                new string[] { "38 años", "25 años", "30 años", "40 años" }, "38 años"),
            ("¿Cómo se llama el órgano que permite que los gatos caigan de pie?", 
                new string[] { "Órgano vestibular", "Órgano de equilibrio", "Órgano felino", "Órgano rotatorio" }, "Órgano vestibular"),
            ("¿Por qué los gatos ronronean?", 
                new string[] { "Comunicación y relajación", "Solo hambre", "Para cazar", "Para asustar" }, "Comunicación y relajación")
        };

        // ================== PIEDRA, PAPEL O TIJERA ==================
        public IActionResult Index()
        {
            rondasGanadas = 0;
            rondasPerdidas = 0;
            vidas = 3;

            ViewBag.RondasGanadas = rondasGanadas;
            ViewBag.RondasPerdidas = rondasPerdidas;
            ViewBag.Vidas = vidas;
            return View();
        }

        [HttpPost]
        public IActionResult Jugar(string eleccion)
        {
            string[] opciones = { "piedra", "papel", "tijera" };
            Random random = new Random();
            string cpu = opciones[random.Next(0, 3)];

            string resultado = "Empate 🤝";

            if (
                (eleccion == "piedra" && cpu == "tijera") ||
                (eleccion == "papel" && cpu == "piedra") ||
                (eleccion == "tijera" && cpu == "papel")
            )
            {
                resultado = "Ganaste 🎉";
                rondasGanadas++;
            }
            else if (eleccion != cpu)
            {
                resultado = "Perdiste 😢";
                rondasPerdidas++;
                vidas--;
            }

            ViewBag.Resultado = $"Elegiste {eleccion}, la CPU eligió {cpu}. {resultado}";
            ViewBag.RondasGanadas = rondasGanadas;
            ViewBag.RondasPerdidas = rondasPerdidas;
            ViewBag.Vidas = vidas;

            if (vidas <= 0)
            {
                ViewBag.Fin = "Perdiste las 3 rondas 💀";
                EstadoMascota.AjustarFelicidad(-10);
            }

            if (rondasGanadas >= 2)
            {
                ViewBag.Fin = "¡Ganaste el 3 de 3! 🎉 +10 puntos de felicidad";
                EstadoMascota.AjustarFelicidad(+10);
            }

            return View("Index");
        }

        public IActionResult Reiniciar()
        {
            rondasGanadas = 0;
            rondasPerdidas = 0;
            vidas = 3;
            return RedirectToAction("Index");
        }

        // ================== PREGUNTAS DE GATOS ==================
        [HttpGet]
    public IActionResult Preguntas()
    {
        preguntaActual = 0;
        puntosActuales = 0;

        ViewBag.Pregunta = preguntasGatos[preguntaActual].pregunta;
        ViewBag.Opciones = preguntasGatos[preguntaActual].opciones;
        ViewBag.PreguntaNum = preguntaActual + 1;
        ViewBag.PuntosJuego = puntosActuales;

        return View();
    }

    [HttpPost]
    public IActionResult Respuesta(string seleccion)
    {
        var correcta = preguntasGatos[preguntaActual].correcta;

        if (seleccion == correcta)
            puntosActuales += 5;
        else
            puntosActuales -= 5;

        preguntaActual++;

        if (preguntaActual >= preguntasGatos.Count)
        {
            // Actualiza la felicidad de la mascota según los puntos acumulados
            EstadoMascota.AjustarFelicidad(puntosActuales);
            return RedirectToAction("Index", "Mascota");
        }

        ViewBag.Pregunta = preguntasGatos[preguntaActual].pregunta;
        ViewBag.Opciones = preguntasGatos[preguntaActual].opciones;
        ViewBag.PreguntaNum = preguntaActual + 1;
        ViewBag.PuntosJuego = puntosActuales;

        return View("Preguntas");
    }
    }
}
