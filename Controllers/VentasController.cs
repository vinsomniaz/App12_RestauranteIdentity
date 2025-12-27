using App12_RestauranteIdentity.Data;
using App12_RestauranteIdentity.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Admin,Cajero")]
public class VentasController : Controller
{
    private readonly ApplicationDbContext _context;

    public VentasController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
        => View(_context.Ventas.ToList());

    public IActionResult Create()
        => View();

    [HttpPost]
    public IActionResult Create(Venta venta)
    {
        if (!ModelState.IsValid)
            return View(venta);

        _context.Ventas.Add(venta);
        _context.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}
