using Microsoft.AspNetCore.Mvc;
using MascotaVirtualMVC.Models;
using System.Timers;





namespace MascotaVirtualMVC.Controllers
{
    public class MascotaController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Felicidad = EstadoMascota.Felicidad;
            ViewBag.Estado = EstadoMascota.Estado;
            return View();
        }

        public IActionResult Alimentar()
        {
            EstadoMascota.AjustarFelicidad(20);
            return RedirectToAction("Index");
        }

        public IActionResult Ignorar()
        {
            EstadoMascota.AjustarFelicidad(-20);
            return RedirectToAction("Index");
        }
    }
}

