using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MvcCubosCarritoJuernes.Extensions;
using MvcCubosCarritoJuernes.Models;
using MvcCubosCarritoJuernes.Repositories;
using System.Threading.Tasks;

namespace MvcCubosCarritoJuernes.Controllers
{
    public class CubosController : Controller
    {
        private readonly RepositoryCubos repo;
        private readonly IMemoryCache memoryCache;
        private readonly IWebHostEnvironment hostEnvironment;
        public CubosController(RepositoryCubos repo, IMemoryCache memoryCache, IWebHostEnvironment hostEnvironment)
        {
            this.repo = repo;
            this.memoryCache = memoryCache;
            this.hostEnvironment = hostEnvironment;
        }

        public async Task<IActionResult> Index(int? idcubo, int? idfavorito)
        {
            if (idcubo != null)
            {
                List<int> ids;

                if (HttpContext.Session.GetObject<List<int>>("carrito") != null)
                {
                    ids = HttpContext.Session.GetObject<List<int>>("carrito");
                }
                else
                {
                    ids = new List<int>();
                }
                ids.Add(idcubo.Value);
                HttpContext.Session.SetObject("carrito", ids);
            }

            if (idfavorito != null)
            {
                List<Cubo> favCubos;
                Cubo cubo = await this.repo.FindCuboByIdAsync(idfavorito.Value);
                if (this.memoryCache.Get<List<Cubo>>("favoritos") != null)
                {
                    favCubos = this.memoryCache.Get<List<Cubo>>("favoritos");
                }
                else
                {
                    favCubos = new List<Cubo>();
                }

                favCubos.Add(cubo);
                this.memoryCache.Set<List<Cubo>>("favoritos", favCubos);
            }

            List<Cubo> cubos = await this.repo.GetListaCubosAsync();
            return View(cubos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string nombre, string modelo, string marca, IFormFile imagen, int precio)
        {
            string rootFolder = this.hostEnvironment.WebRootPath;
            string fileName = imagen.FileName;
            string path = Path.Combine(rootFolder, "images", fileName);
            using (Stream stream = new FileStream(path, FileMode.Create))
            {
                await imagen.CopyToAsync(stream);
            }
            await this.repo.InsertCuboAsync(nombre, modelo, marca, fileName, precio);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int idcubo)
        {
            Cubo cubo = await this.repo.FindCuboByIdAsync(idcubo);
            return View(cubo);
        }

        public async Task<IActionResult> Favoritos(int? ideliminar)
        {
            if (ideliminar != null)
            {
                List<Cubo> favCubos = this.memoryCache.Get<List<Cubo>>("favoritos");
                Cubo cubo = favCubos.Find(c => c.IdCubo == ideliminar.Value);
                favCubos.Remove(cubo);
                if (favCubos.Count == 0)
                {
                    this.memoryCache.Remove("favoritos");
                }
                else
                {
                    this.memoryCache.Set<List<Cubo>>("favoritos", favCubos);
                }
            }
            return View();
        }

        public async Task<IActionResult> Carrito(int? ideliminar, int? comprar)
        {
            if (comprar != null)
            {
                List<int> carrito = HttpContext.Session.GetObject<List<int>>("carrito");
                foreach (int id in carrito)
                {
                    Cubo cubo = await this.repo.FindCuboByIdAsync(id);
                    await this.repo.InsertCompraAsync(cubo.IdCubo, 1, cubo.Precio);
                }
                HttpContext.Session.Remove("carrito");
                return RedirectToAction("Carrito");
            }

            if (ideliminar != null)
            {
                List<int> carrito = HttpContext.Session.GetObject<List<int>>("carrito");

                carrito.Remove(ideliminar.Value);

                if (carrito.Count == 0)
                {
                    HttpContext.Session.Remove("carrito");
                    return RedirectToAction("Carrito");
                }
                else
                {
                    HttpContext.Session.SetObject("carrito", carrito);
                }
            }

            List<int> listaIds = HttpContext.Session.GetObject<List<int>>("carrito");
            List<Cubo> cubos = await this.repo.GetListaCubosInSessionAsync(listaIds);
            return View(cubos);
        }
    }
}
