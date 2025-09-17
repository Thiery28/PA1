using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PinateriaSystem.Models;

namespace PinateriaSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Datos para el dashboard
            ViewBag.TotalClientes = await _context.Clientes.CountAsync();
            ViewBag.TotalProductos = await _context.Productos.CountAsync();
            ViewBag.TotalVentas = await _context.Ventas.CountAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}