using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Models;

namespace Store.Controllers
{
    [Authorize(Roles = "Admin,Employe")]
    public class CategoriesController : Controller
{
 private readonly StoreDbContext _context;

  public CategoriesController(StoreDbContext context)
        {
     _context = context;
        }

        // GET: Categories
    public async Task<IActionResult> Index()
        {
      return View(await _context.Categories.ToListAsync());
        }

  // GET: Categories/Details/5
        public async Task<IActionResult> Details(int? id)
 {
       if (id == null)
    {
 return NotFound();
 }

 var categorie = await _context.Categories
     .Include(c => c.Produits)
 .FirstOrDefaultAsync(m => m.Id == id);

       if (categorie == null)
   {
return NotFound();
    }

   return View(categorie);
}

      // GET: Categories/Create
        public IActionResult Create()
        {
    return View();
        }

     // POST: Categories/Create
   [HttpPost]
        [ValidateAntiForgeryToken]
 public async Task<IActionResult> Create([Bind("Nom,Description")] Categorie categorie)
     {
    if (ModelState.IsValid)
   {
     categorie.DateCreation = DateTime.Now;
      _context.Add(categorie);
         await _context.SaveChangesAsync();

   TempData["Success"] = "Catégorie créée avec succès.";
     return RedirectToAction(nameof(Index));
     }
  return View(categorie);
        }

        // GET: Categories/Edit/5
   public async Task<IActionResult> Edit(int? id)
  {
  if (id == null)
   {
      return NotFound();
       }

 var categorie = await _context.Categories.FindAsync(id);
         if (categorie == null)
  {
       return NotFound();
     }
         return View(categorie);
        }

  // POST: Categories/Edit/5
   [HttpPost]
    [ValidateAntiForgeryToken]
   public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Description,DateCreation")] Categorie categorie)
{
   if (id != categorie.Id)
         {
 return NotFound();
            }

    if (ModelState.IsValid)
     {
            try
         {
     _context.Update(categorie);
       await _context.SaveChangesAsync();
     TempData["Success"] = "Catégorie modifiée avec succès.";
  }
              catch (DbUpdateConcurrencyException)
  {
          if (!CategorieExists(categorie.Id))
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
    return View(categorie);
        }

  // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
    if (id == null)
            {
    return NotFound();
            }

   var categorie = await _context.Categories
     .Include(c => c.Produits)
   .FirstOrDefaultAsync(m => m.Id == id);

if (categorie == null)
    {
   return NotFound();
    }

   return View(categorie);
        }

   // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
 [ValidateAntiForgeryToken]
  public async Task<IActionResult> DeleteConfirmed(int id)
        {
   var categorie = await _context.Categories
      .Include(c => c.Produits)
 .FirstOrDefaultAsync(c => c.Id == id);

   if (categorie != null)
   {
    if (categorie.Produits.Any())
    {
         TempData["Error"] = "Impossible de supprimer cette catégorie car elle contient des produits.";
     return RedirectToAction(nameof(Index));
         }

    _context.Categories.Remove(categorie);
await _context.SaveChangesAsync();
  TempData["Success"] = "Catégorie supprimée avec succès.";
  }

          return RedirectToAction(nameof(Index));
        }

   private bool CategorieExists(int id)
        {
      return _context.Categories.Any(e => e.Id == id);
        }
    }
}
