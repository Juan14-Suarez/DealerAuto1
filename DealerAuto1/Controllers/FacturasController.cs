using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DealerAuto1.Models;
using System.Linq;
using System.Threading.Tasks;

namespace DealerAuto1.Controllers
{
    public class FacturasController : Controller
    {
        private readonly ConcensionariosContext _context;

        public FacturasController(ConcensionariosContext context)
        {
            _context = context;
        }

        // GET: Facturas/Create
        public IActionResult Create()
        {
            var autos = _context.Vehiculos
                .Select(a => new {
                    a.IdVehiculo,
                    Display = a.Marca + " " + a.Modelo + " (" + a.Color + ") - " + a.Vin
                })
                .ToList();
            ViewBag.Autos = new SelectList(autos, "IdVehiculo", "Display");

            var clientes = _context.Clientes
                .Select(c => new {
                    c.IdCliente,
                    Display = c.Nombre
                }).ToList();
            ViewBag.Clientes = new SelectList(clientes, "IdCliente", "Display");

            var empleados = _context.Usuarios
                .Select(e => new {
                    e.Id,
                    Display = e.NombreCompleto
                }).ToList();
            ViewBag.Empleados = new SelectList(empleados, "Id", "Display");

            return View();
        }

        // POST: Facturas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Factura factura)
        {

            factura.FechaVenta = DateTime.Now; // Se asigna automáticamente

            // Obtener el precio del auto automaticamente (opcional)
            var auto = await _context.Vehiculos.FindAsync(factura.IdVehiculo);
            if (auto != null)
            {
                factura.PrecioVenta = auto.Precio ?? factura.PrecioVenta;
            }

            if (ModelState.IsValid)
            {
                _context.Add(factura);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // En caso de error
            var autos = _context.Vehiculos
                .Select(a => new {
                    a.IdVehiculo,
                    Display = a.Marca + " " + a.Modelo + " (" + a.Color + ") - " + a.Vin
                })
                .ToList();
            ViewBag.Autos = new SelectList(autos, "IdVehiculo", "Display");

            var clientes = _context.Clientes
                .Select(c => new {
                    c.IdCliente,
                    Display = c.Nombre
                }).ToList();
            ViewBag.Clientes = new SelectList(clientes, "IdCliente", "Display");

            var empleados = _context.Usuarios
                .Select(e => new {
                    e.Id,
                    Display = e.NombreCompleto
                }).ToList();
            ViewBag.Empleados = new SelectList(empleados, "Id", "Display");

            return View(factura);
        }

        // GET: Facturas
        public async Task<IActionResult> Index(string Buscar)
        {
            var facturas = _context.Factura
                .Include(f => f.Vehiculo)
                .Include(f => f.Cliente)
                .Include(f => f.Empleado)
                .AsQueryable();

            ViewBag.BusquedaActual = Buscar;

            if (!string.IsNullOrEmpty(Buscar) && int.TryParse(Buscar, out int buscarId))
            {
                // Filtramos solo por IdVehiculo
                facturas = facturas.Where(f => f.Vehiculo.IdVehiculo == buscarId);
            }

            return View(await facturas.ToListAsync());
        }

        // GET: Facturas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var factura = await _context.Factura
                .Include(f => f.Vehiculo)
                .Include(f => f.Cliente)
                .Include(f => f.Empleado)
                .FirstOrDefaultAsync(m => m.IdFactura == id);

            if (factura == null)
            {
                return NotFound();
            }

            return View(factura);
        }

        // GET: Facturas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var factura = await _context.Factura.FindAsync(id);
            if (factura == null)
            {
                return NotFound();
            }

            // Recargar listas desplegables
            ViewBag.Autos = new SelectList(_context.Vehiculos
                .Select(a => new
                {
                    a.IdVehiculo,
                    Display = a.Marca + " " + a.Modelo + " (" + a.Color + ") - " + a.Vin
                }),
                "IdVehiculo", "Display", factura.IdVehiculo);

            ViewBag.Clientes = new SelectList(_context.Clientes
                .Select(c => new { c.IdCliente, Display = c.Nombre }),
                "IdCliente", "Display", factura.IdCliente);

            ViewBag.Empleados = new SelectList(_context.Usuarios
                .Select(e => new { e.Id, Display = e.NombreCompleto }),
                "Id", "Display", factura.IdEmpleado);

            return View(factura);
        }

        // POST: Facturas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Factura factura)
        {
            if (id != factura.IdFactura)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(factura);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Factura.Any(e => e.IdFactura == factura.IdFactura))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // Si hay error, volver a cargar listas
            ViewBag.Autos = new SelectList(_context.Vehiculos
                .Select(a => new
                {
                    a.IdVehiculo,
                    Display = a.Marca + " " + a.Modelo + " (" + a.Color + ") - " + a.Vin
                }),
                "IdVehiculo", "Display", factura.IdVehiculo);

            ViewBag.Clientes = new SelectList(_context.Clientes
                .Select(c => new { c.IdCliente, Display = c.Nombre }),
                "IdCliente", "Display", factura.IdCliente);

            ViewBag.Empleados = new SelectList(_context.Usuarios
                .Select(e => new { e.Id, Display = e.NombreCompleto }),
                "Id", "Display", factura.IdEmpleado);

            return View(factura);
        }


        // GET: Facturas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var factura = await _context.Factura
                .Include(f => f.Vehiculo)
                .Include(f => f.Cliente)
                .Include(f => f.Empleado)
                .FirstOrDefaultAsync(m => m.IdFactura == id);

            if (factura == null)
            {
                return NotFound();
            }

            return View(factura);
        }

        // POST: Facturas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var factura = await _context.Factura.FindAsync(id);
            if (factura != null)
            {
                _context.Factura.Remove(factura);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // Imprimir
        public async Task<IActionResult> Print(string buscar)
        {
            var facturas = _context.Factura
               .Include(f => f.Vehiculo)
               .Include(f => f.Cliente)
               .Include(f => f.Empleado)
               .AsQueryable();

            ViewBag.BusquedaActual = buscar;

            if (!string.IsNullOrEmpty(buscar) && int.TryParse(buscar, out int buscarId))
            {
                // Filtramos solo por IdVehiculo
                facturas = facturas.Where(f => f.Vehiculo.IdVehiculo == buscarId);
            }

            var model = await facturas.ToListAsync();
            return View(model);
        }
    }
}
