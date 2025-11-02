using Microsoft.AspNetCore.Mvc;

namespace CelsiusAFahrenheit.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Convertir(string celsius)
        {
            if (string.IsNullOrEmpty(celsius))
            {
                ViewBag.Error = "Por favor ingrese una temperatura en Celsius";
                return View("Index");
            }

            double temperaturaCelsius;
            if (!double.TryParse(celsius, out temperaturaCelsius))
            {
                ViewBag.Error = "Por favor ingrese un número válido";
                return View("Index");
            }

            double fahrenheit = (temperaturaCelsius * 9.0 / 5.0) + 32;

            ViewBag.Celsius = temperaturaCelsius;
            ViewBag.Fahrenheit = fahrenheit;

            return View("Resultado");
        }
    }
}

