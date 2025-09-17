using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PinateriaSystem.Models;
using System.Globalization;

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
            // ======================
            // Totales para tarjetas
            // ======================
            ViewBag.TotalClientes = await _context.Clientes.CountAsync();
            ViewBag.TotalProductos = await _context.Productos.CountAsync();
            ViewBag.TotalVentas = await _context.Ventas.CountAsync();

            // ======================
            // Últimas 5 ventas
            // ======================
            var ultimasVentas = await _context.Ventas
                .Include(v => v.Cliente)
                .OrderByDescending(v => v.FechaVenta)
                .Take(5)
                .ToListAsync();

            ViewBag.UltimasVentas = ultimasVentas;

            // ======================
            // Ventas por mes (para gráfico)
            // ======================
            var ventasPorMes = await _context.Ventas
                .GroupBy(v => new { v.FechaVenta.Year, v.FechaVenta.Month })
                .Select(g => new
                {
                    Mes = g.Key.Month,
                    Anio = g.Key.Year,
                    Total = g.Count()
                })
                .OrderBy(g => g.Anio)
                .ThenBy(g => g.Mes)
                .ToListAsync();

            ViewBag.VentasPorMes = ventasPorMes.Select(v => new
            {
                MesNombre = CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(v.Mes),
                v.Total
            }).ToList();

            // ======================
            // Productos más vendidos (TOP 5)
            // ======================
            var productosMasVendidos = await _context.DetalleVentas
                .Include(d => d.Producto)
                .GroupBy(d => d.Producto.NombreProducto)
                .Select(g => new
                {
                    Producto = g.Key,
                    CantidadVendida = g.Sum(x => x.Cantidad)
                })
                .OrderByDescending(x => x.CantidadVendida)
                .Take(5)
                .ToListAsync();

            ViewBag.ProductosMasVendidos = productosMasVendidos;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
