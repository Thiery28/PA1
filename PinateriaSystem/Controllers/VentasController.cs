using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PinateriaSystem.Models;

namespace PinateriaSystem.Controllers
{
    public class VentasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VentasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Ventas
        public async Task<IActionResult> Index()
        {
            var ventas = _context.Ventas.Include(v => v.Cliente);
            return View(await ventas.ToListAsync());
        }

        // GET: Ventas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .FirstOrDefaultAsync(m => m.VentaID == id);
            if (venta == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        // GET: Ventas/Create
        public IActionResult Create()
        {
            // SelectList con Nombre (DNI)
            var clientes = _context.Clientes
                .Select(c => new
                {
                    ClienteID = c.ClienteID,
                    Nombre = c.NombreCliente + " (" + c.DNI + ")"
                })
                .ToList();

            ViewData["ClienteID"] = new SelectList(clientes, "ClienteID", "Nombre");
            return View();
        }

        // POST: Ventas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("VentaID,ClienteID,FechaVenta,Subtotal,IGV,Total")] Venta venta)
        {
            if (ModelState.IsValid)
            {
                // Calcular IGV y Total automáticamente
                var igvRate = 0.18m;
                venta.IGV = Math.Round(venta.Subtotal * igvRate, 2);
                venta.Total = Math.Round(venta.Subtotal + venta.IGV, 2);

                _context.Add(venta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var clientes = _context.Clientes
                .Select(c => new
                {
                    ClienteID = c.ClienteID,
                    Nombre = c.NombreCliente + " (" + c.DNI + ")"
                })
                .ToList();

            ViewData["ClienteID"] = new SelectList(clientes, "ClienteID", "Nombre", venta.ClienteID);
            return View(venta);
        }

        // GET: Ventas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas.FindAsync(id);
            if (venta == null)
            {
                return NotFound();
            }

            var clientes = _context.Clientes
                .Select(c => new
                {
                    ClienteID = c.ClienteID,
                    Nombre = c.NombreCliente + " (" + c.DNI + ")"
                })
                .ToList();

            ViewData["ClienteID"] = new SelectList(clientes, "ClienteID", "Nombre", venta.ClienteID);
            return View(venta);
        }

        // POST: Ventas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("VentaID,ClienteID,FechaVenta,Subtotal,IGV,Total")] Venta venta)
        {
            if (id != venta.VentaID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Calcular IGV y Total automáticamente
                    var igvRate = 0.18m;
                    venta.IGV = Math.Round(venta.Subtotal * igvRate, 2);
                    venta.Total = Math.Round(venta.Subtotal + venta.IGV, 2);

                    _context.Update(venta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VentaExists(venta.VentaID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            var clientes = _context.Clientes
                .Select(c => new
                {
                    ClienteID = c.ClienteID,
                    Nombre = c.NombreCliente + " (" + c.DNI + ")"
                })
                .ToList();

            ViewData["ClienteID"] = new SelectList(clientes, "ClienteID", "Nombre", venta.ClienteID);
            return View(venta);
        }

        // GET: Ventas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var venta = await _context.Ventas
                .Include(v => v.Cliente)
                .FirstOrDefaultAsync(m => m.VentaID == id);
            if (venta == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        // POST: Ventas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta != null)
            {
                _context.Ventas.Remove(venta);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VentaExists(int id)
        {
            return _context.Ventas.Any(e => e.VentaID == id);
        }
    }
}
