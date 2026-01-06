using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Models;

namespace Store.Controllers
{
[Authorize(Roles = "Admin,Employe")]
    public class FournisseursController : Controller
    {
 private readonly StoreDbContext _context;

        public FournisseursController(StoreDbContext context)
    {
      _context = context;
        }

 // GET: Fournisseurs
    public async Task<IActionResult> Index()
     {
  return View(await _context.Fournisseurs.Where(f => f.EstActif).ToListAsync());
        }

        // GET: Fournisseurs/Details/5
  public async Task<IActionResult> Details(int? id)
  {
 if (id == null)
    {
   return NotFound();
         }

         var fournisseur = await _context.Fournisseurs
    .Include(f => f.Achats)
   .FirstOrDefaultAsync(m => m.Id == id);

 if (fournisseur == null)
     {
    return NotFound();
  }

   return View(fournisseur);
}

     // GET: Fournisseurs/Create
    public IActionResult Create()
        {
  return View();
        }

      // POST: Fournisseurs/Create
    [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nom,Contact,Email,Telephone,Adresse,Ville,Pays")] Fournisseur fournisseur)
     {
if (ModelState.IsValid)
{
   fournisseur.DateCreation = DateTime.Now;
 _context.Add(fournisseur);
      await _context.SaveChangesAsync();

   TempData["Success"] = "Fournisseur créé avec succès.";
       return RedirectToAction(nameof(Index));
   }
   return View(fournisseur);
      }

     // GET: Fournisseurs/Edit/5
public async Task<IActionResult> Edit(int? id)
  {
     if (id == null)
       {
return NotFound();
   }

         var fournisseur = await _context.Fournisseurs.FindAsync(id);
      if (fournisseur == null)
   {
    return NotFound();
         }
    return View(fournisseur);
     }

  // POST: Fournisseurs/Edit/5
      [HttpPost]
       [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Contact,Email,Telephone,Adresse,Ville,Pays,EstActif,DateCreation")] Fournisseur fournisseur)
  {
         if (id != fournisseur.Id)
 {
         return NotFound();
   }

 if (ModelState.IsValid)
   {
        try
       {
   _context.Update(fournisseur);
 await _context.SaveChangesAsync();
     TempData["Success"] = "Fournisseur modifié avec succès.";
    }
    catch (DbUpdateConcurrencyException)
     {
       if (!FournisseurExists(fournisseur.Id))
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
  return View(fournisseur);
        }

 // GET: Fournisseurs/Delete/5
        public async Task<IActionResult> Delete(int? id)
 {
if (id == null)
  {
return NotFound();
   }

  var fournisseur = await _context.Fournisseurs
    .FirstOrDefaultAsync(m => m.Id == id);

      if (fournisseur == null)
 {
       return NotFound();
 }

  return View(fournisseur);
   }

  // POST: Fournisseurs/Delete/5
[HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
   var fournisseur = await _context.Fournisseurs.FindAsync(id);
 if (fournisseur != null)
  {
     // Soft delete
   fournisseur.EstActif = false;
    _context.Update(fournisseur);
      await _context.SaveChangesAsync();

      TempData["Success"] = "Fournisseur désactivé avec succès.";
  }

     return RedirectToAction(nameof(Index));
     }

private bool FournisseurExists(int id)
        {
    return _context.Fournisseurs.Any(e => e.Id == id);
      }
    }
}
