using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DealerAuto1.Models;

namespace DealerAuto1.Controllers
{
    public class PagosController : Controller
    {
        private readonly ConcensionariosContext _context;

        public PagosController(ConcensionariosContext context)
        {
            _context = context;
        }

        // GET: Pagos
        public async Task<IActionResult> Index(string Buscar)
        {
            var pagos = _context.Pagos
                            .Include(p => p.IdVentaNavigation)
                            .AsQueryable();
            if (!string.IsNullOrEmpty(Buscar) && int.TryParse(Buscar, out int BuscarId))
            {
                pagos = pagos.Where(p => p.IdVenta.HasValue && p.IdVenta.Value == BuscarId);
            }

            ViewBag.BusquedaActual = Buscar;
            return View(await pagos.ToListAsync());
        }

        // GET: Pagos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pago = await _context.Pagos
                .Include(p => p.IdVentaNavigation)
                .FirstOrDefaultAsync(m => m.IdPago == id);
            if (pago == null)
            {
                return NotFound();
            }

            return View(pago);
        }

        // GET: Pagos/Create
        public IActionResult Create()
        {
            ViewData["IdVenta"] = new SelectList(_context.Ventas, "IdVenta", "IdVenta");
            return View();
        }

        // POST: Pagos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdPago,IdVenta,FechaPago,Monto,MetodoPago,FechaRegistro")] Pago pago)
        {
            if (ModelState.IsValid)
            {
                _context.Add(pago);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdVenta"] = new SelectList(_context.Ventas, "IdVenta", "IdVenta", pago.IdVenta);
            return View(pago);
        }

        // GET: Pagos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pago = await _context.Pagos.FindAsync(id);
            if (pago == null)
            {
                return NotFound();
            }
            ViewData["IdVenta"] = new SelectList(_context.Ventas, "IdVenta", "IdVenta", pago.IdVenta);
            return View(pago);
        }

        // POST: Pagos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdPago,IdVenta,FechaPago,Monto,MetodoPago,FechaRegistro")] Pago pago)
        {
            if (id != pago.IdPago)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pago);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PagoExists(pago.IdPago))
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
            ViewData["IdVenta"] = new SelectList(_context.Ventas, "IdVenta", "IdVenta", pago.IdVenta);
            return View(pago);
        }

        // GET: Pagos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pago = await _context.Pagos
                .Include(p => p.IdVentaNavigation)
                .FirstOrDefaultAsync(m => m.IdPago == id);
            if (pago == null)
            {
                return NotFound();
            }

            return View(pago);
        }

        // POST: Pagos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pago = await _context.Pagos.FindAsync(id);
            if (pago != null)
            {
                _context.Pagos.Remove(pago);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PagoExists(int id)
        {
            return _context.Pagos.Any(e => e.IdPago == id);
        }

        // Imprimir
        public async Task<IActionResult> Print(string buscar)
        {
            var pagos = _context.Pagos
                            .Include(p => p.IdVentaNavigation)
                            .AsQueryable();
            if (!string.IsNullOrEmpty(buscar) && int.TryParse(buscar, out int BuscarId))
            {
                pagos = pagos.Where(p => p.IdVenta.HasValue && p.IdVenta.Value == BuscarId);
            }

            var model = await pagos.ToListAsync();
            return View(model);
        }
    }
}
