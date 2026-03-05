using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MvcCubosCarritoJuernes.Extensions;
using MvcCubosCarritoJuernes.Helpers;
using MvcCubosCarritoJuernes.Models;
using MvcCubosCarritoJuernes.Repositories;

namespace MvcCubosCarritoJuernes.Controllers
{
    public class CubosController : Controller
    {
        private RepositoryCubos repo;
        private IMemoryCache memoryCache;
        private HelperPathProvider helper;
        public CubosController(RepositoryCubos repo, IMemoryCache memoryCache, HelperPathProvider helper)
        {
            this.repo = repo;
            this.memoryCache = memoryCache;
            this.helper = helper;
        }

        public async Task<IActionResult> Index(int? idcubo, int? idfavorito)
        {
            if(idfavorito != null)
            {
                List<Cubo> cubosFavoritos;
                if(this.memoryCache.Get("FAVORITOS") == null)
                {
                    cubosFavoritos = new List<Cubo>();
                } else
                {
                    cubosFavoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                }
                Cubo cuboFavorito = await this.repo.FindCuboAsync(idfavorito.Value);
                cubosFavoritos.Add(cuboFavorito);
                this.memoryCache.Set("FAVORITOS", cubosFavoritos);
            }

            if(idcubo != null)
            {
                List<int> idsCubos;
                if(HttpContext.Session.GetObject<List<int>>("IDSCUBOS") != null)
                {
                    idsCubos = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
                } else
                {
                    idsCubos = new List<int>();
                }
                idsCubos.Add(idcubo.Value);
                HttpContext.Session.SetObject("IDSCUBOS", idsCubos);
            }
            List<Cubo> cubos = await this.repo.GetCubosAsync();
            return View(cubos);
        }

        public async Task<IActionResult> Details(int idcubo)
        {
            Cubo cubo = await this.repo.FindCuboAsync(idcubo);
            return View(cubo);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(int idCubo, string nombre, string marca, string modelo, IFormFile fichero, int precio)
        {
            string fileName = fichero.FileName;
            string path = this.helper.MapPath(fileName, Folders.Images);
            string urlPath = this.helper.MapUrlPath(fileName, Folders.Images);

            using(Stream stream = new FileStream(path, FileMode.Create))
            {
                await fichero.CopyToAsync(stream);
            }

            await this.repo.InsertCuboAsync(idCubo, nombre, modelo, marca, fileName, precio);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int idcubo)
        {
            Cubo cubo = await this.repo.FindCuboAsync(idcubo);
            return View(cubo);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Cubo cubo)
        {
            await this.repo.UpdateCuboAsync(cubo.IdCubo, cubo.Nombre, cubo.Modelo, cubo.Marca, cubo.Imagen, cubo.Precio);
            return RedirectToAction("Index");
        }

        public IActionResult CubosFavoritos(int? ideliminar)
        {
            if(ideliminar != null)
            {
                List<Cubo> cubosFavoritos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
                Cubo delete = cubosFavoritos.Find(x => x.IdCubo == ideliminar.Value);
                cubosFavoritos.Remove(delete);
                if(cubosFavoritos.Count == 0)
                {
                    this.memoryCache.Remove("FAVORITOS");
                } else
                {
                    memoryCache.Set("FAVORITOS", cubosFavoritos);
                }
            }
            return View();
        }

        public async Task<IActionResult> CarritoCubos(int? ideliminar)
        {
            List<int> idsCubos = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            if(idsCubos == null)
            {
                return View();
            } else
            {
                if(ideliminar != null)
                {
                    idsCubos.Remove(ideliminar.Value);
                    if(idsCubos.Count == 0)
                    {
                        HttpContext.Session.Remove("IDSCUBOS");
                    } else
                    {
                        HttpContext.Session.SetObject("IDSCUBOS", idsCubos);
                    }
                }
                List<Cubo> cubos = await this.repo.GetCubosSessionAsync(idsCubos);
                return View(cubos);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CarritoCubos()
        {
            List<int> idsCubos = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");
            if(idsCubos == null)
            {
                return View();
            } else
            {
                foreach (int idcubo in idsCubos)
                {
                    Cubo cubo = await this.repo.FindCuboAsync(idcubo);
                    await this.repo.RealizarCompra(cubo.IdCubo, 1, cubo.Precio);
                }
                ViewData["MENSAJE"] = "Compra realizada";
                HttpContext.Session.Remove("IDSCUBOS");
                return View();
            }
        }
    }
}
