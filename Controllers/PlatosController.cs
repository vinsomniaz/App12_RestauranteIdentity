using App12_RestauranteIdentity.Data;
using App12_RestauranteIdentity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Admin")]
public class PlatosController : Controller
{
    private readonly ApplicationDbContext _context;

    public PlatosController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
        => View(_context.Platos.ToList());

    public IActionResult Create()
        => View();

    [HttpPost]
    public IActionResult Create(Plato plato)
    {
        if (!ModelState.IsValid)
            return View(plato);

        _context.Platos.Add(plato);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}
