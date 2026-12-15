using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using gestion_hotel.Models;

namespace gestion_hotel.Controllers
{
    public class ReservationServicesController : Controller
    {
        private readonly GestionHotelDbContext _context;

        public ReservationServicesController(GestionHotelDbContext context)
        {
            _context = context;
        }

        // GET: ReservationServices
        public async Task<IActionResult> Index()
        {
            var gestionHotelDbContext = _context.ReservationServices.Include(r => r.IdClientNavigation).Include(r => r.IdServiceNavigation);
            return View(await gestionHotelDbContext.ToListAsync());
        }

        // GET: ReservationServices/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservationService = await _context.ReservationServices
                .Include(r => r.IdClientNavigation)
                .Include(r => r.IdServiceNavigation)
                .FirstOrDefaultAsync(m => m.IdReservationService == id);
            if (reservationService == null)
            {
                return NotFound();
            }

            return View(reservationService);
        }

        // GET: ReservationServices/Create
        public IActionResult Create()
        {
            ViewData["IdClient"] = new SelectList(_context.Clients, "IdClient", "IdClient");
            ViewData["IdService"] = new SelectList(_context.Services, "IdService", "IdService");
            return View();
        }

        // POST: ReservationServices/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdReservationService,IdClient,IdService,Date,Heure,Statut,Quantite")] ReservationService reservationService)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reservationService);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdClient"] = new SelectList(_context.Clients, "IdClient", "IdClient", reservationService.IdClient);
            ViewData["IdService"] = new SelectList(_context.Services, "IdService", "IdService", reservationService.IdService);
            return View(reservationService);
        }

        // GET: ReservationServices/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservationService = await _context.ReservationServices.FindAsync(id);
            if (reservationService == null)
            {
                return NotFound();
            }
            ViewData["IdClient"] = new SelectList(_context.Clients, "IdClient", "IdClient", reservationService.IdClient);
            ViewData["IdService"] = new SelectList(_context.Services, "IdService", "IdService", reservationService.IdService);
            return View(reservationService);
        }

        // POST: ReservationServices/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdReservationService,IdClient,IdService,Date,Heure,Statut,Quantite")] ReservationService reservationService)
        {
            if (id != reservationService.IdReservationService)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservationService);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservationServiceExists(reservationService.IdReservationService))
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
            ViewData["IdClient"] = new SelectList(_context.Clients, "IdClient", "IdClient", reservationService.IdClient);
            ViewData["IdService"] = new SelectList(_context.Services, "IdService", "IdService", reservationService.IdService);
            return View(reservationService);
        }

        // GET: ReservationServices/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservationService = await _context.ReservationServices
                .Include(r => r.IdClientNavigation)
                .Include(r => r.IdServiceNavigation)
                .FirstOrDefaultAsync(m => m.IdReservationService == id);
            if (reservationService == null)
            {
                return NotFound();
            }

            return View(reservationService);
        }

        // POST: ReservationServices/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservationService = await _context.ReservationServices.FindAsync(id);
            if (reservationService != null)
            {
                _context.ReservationServices.Remove(reservationService);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReservationServiceExists(int id)
        {
            return _context.ReservationServices.Any(e => e.IdReservationService == id);
        }
    }
}
