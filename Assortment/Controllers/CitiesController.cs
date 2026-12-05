
using Assortment.Data;
using Assortment.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class CitiesController : Controller
{
    private readonly AppDbContext _context;

    public CitiesController(AppDbContext context)
    {
        _context = context;
    }


    // GET: CITYS
  
    public async Task<IActionResult> Index(bool includeInactive = false, Guid? stateId = null, CancellationToken ct = default)
    {
        var q = _context.Cities.Include(s => s.State).AsNoTracking().AsQueryable();
        if (!includeInactive) q = q.Where(s => s.IsActive);
        if (stateId is not null) q = q.Where(s => s.StateId == stateId);
        ViewBag.IncludeInactive = includeInactive;
        ViewBag.StateId = stateId;
        ViewBag.States = new SelectList(await _context.States.OrderBy(c => c.Name).ToListAsync(ct), "Id", "Name", stateId);
        return View(await q.OrderBy(s => s.Name).ToListAsync(ct));
    }

    // GET: CITYS/Details/5
    public async Task<IActionResult> Details(System.Guid? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var city = await _context.Cities
            .Include(s=>s.State)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
        if (city == null)
        {
            return NotFound();
        }

        return View(city);
    }

    // GET: CITYS/Create
    public async Task<IActionResult> Create(CancellationToken ct = default)
    {
        await PopulateStatesAsync(ct);
        return View();
    }

    // POST: CITYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(City model, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
        {
            await PopulateStatesAsync(ct, model.StateId);
            return View(model);
        }
       
        model.Id = Guid.NewGuid(); model.CreatedAt = DateTimeOffset.UtcNow;
        _context.Cities.Add(model);
        await _context.SaveChangesAsync(ct);
        TempData["Success"] = $"Город «{model.Name}» создан";
        return RedirectToAction(nameof(Index));
    }

    // GET: CITYS/Edit/5
    public async Task<IActionResult> Edit(System.Guid? id, CancellationToken ct = default)
    {
        var c = await _context.Cities.FindAsync(new object[] { id }, ct);
        if (c is null) return NotFound();
        await PopulateStatesAsync(ct, c.StateId);
        return View(c);
    }

    // POST: CITYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(System.Guid? id, City model, CancellationToken ct = default)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            await PopulateStatesAsync(ct, model.StateId);
            return View(model);
        }

        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) { await PopulateStatesAsync(ct, model.StateId); return View(model); }
        var e = await _context.Cities.FindAsync(new object[] { id }, ct);
        if (e is null) return NotFound();
        e.StateId = model.StateId; e.Name = model.Name; e.Translate = model.Translate;
        e.IsActive = model.IsActive; e.UpdatedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync(ct);
        TempData["Success"] = $"Город «{e.Name}» обновлен";
        return RedirectToAction(nameof(Index));
                        
    }

    // GET: CITYS/Delete/5
    public async Task<IActionResult> Delete(System.Guid? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var city = await _context.Cities
            .FirstOrDefaultAsync(m => m.Id == id);
        if (city == null)
        {
            return NotFound();
        }

        return View(city);
    }

    // POST: CITYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(System.Guid? id)
    {
        var city = await _context.Cities.FindAsync(id);
        if (city != null)
        {
            _context.Cities.Remove(city);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CityExists(System.Guid? id)
    {
        return _context.Cities.Any(e => e.Id == id);
    }

    private async Task PopulateStatesAsync(CancellationToken ct, Guid? selected = null)
    {
        ViewBag.States = new SelectList(
            await _context.States.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync(ct),
            "Id", "Name", selected);
    }
}
