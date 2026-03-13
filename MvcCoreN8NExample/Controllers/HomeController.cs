using System.Diagnostics;
using System.Reflection.Metadata;
using Microsoft.AspNetCore.Mvc;
using MvcCoreN8NExample.Models;
using MvcCoreN8NExample.Services;

namespace MvcCoreN8NExample.Controllers
{
    public class HomeController : Controller
    {
        private N8NService service;

        public HomeController(N8NService service)
        {
            this.service = service;
        }

        public IActionResult Index()
        {
            List<string> urlList = new List<string>();
            urlList.Add("https://www.marca.com/");
            urlList.Add("https://marmota.me/");
            urlList.Add("https://www.normacomics.com/");
            urlList.Add("https://cram.org/catalogo-de-especies/peces/elasmobranquios/tiburon-blanco/");
            ViewData["URLS"] = urlList;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string paginaweb)
        {
            Response response =
                await this.service.Execute(paginaweb);
            List<string> urlList = new List<string>();
            urlList.Add("https://www.marca.com/");
            urlList.Add("https://marmota.me/");
            urlList.Add("https://www.normacomics.com/");
            urlList.Add("https://cram.org/catalogo-de-especies/peces/elasmobranquios/tiburon-blanco/");
            ViewData["URLS"] = urlList;
            return View(response.Imagenes);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
