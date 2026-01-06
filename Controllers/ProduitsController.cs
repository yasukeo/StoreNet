using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Models;

namespace Store.Controllers
{
    [Authorize(Roles = "Admin,Employe")]
    public class ProduitsController : Controller
    {
  private readonly StoreDbContext _context;

        public ProduitsController(StoreDbContext context)
     {
  _context = context;
        }

  // GET: Produits
        public async Task<IActionResult> Index(string? searchString, int? categorieId, bool? stockFaible)
     {
     ViewData["CurrentFilter"] = searchString;
ViewData["CurrentCategorie"] = categorieId;
  ViewData["StockFaible"] = stockFaible;
   ViewData["Categories"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom");

   var produits = _context.Produits.Include(p => p.Categorie).AsQueryable();

       if (!string.IsNullOrEmpty(searchString))
   {
     produits = produits.Where(p => p.Nom.Contains(searchString) || p.Code.Contains(searchString));
            }

     if (categorieId.HasValue)
     {
produits = produits.Where(p => p.CategorieId == categorieId);
       }

if (stockFaible == true)
  {
      produits = produits.Where(p => p.QuantiteEnStock <= p.SeuilAlerte);
      }

   return View(await produits.OrderBy(p => p.Nom).ToListAsync());
        }

       // GET: Produits/Details/5
        public async Task<IActionResult> Details(int? id)
     {
            if (id == null)
      {
return NotFound();
  }

        var produit = await _context.Produits
       .Include(p => p.Categorie)
  .FirstOrDefaultAsync(m => m.Id == id);

   if (produit == null)
 {
return NotFound();
         }

    return View(produit);
        }

        // GET: Produits/Create
  public async Task<IActionResult> Create()
{
    ViewData["CategorieId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom");
         return View();
        }

        // POST: Produits/Create
      [HttpPost]
   [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Code,Nom,Description,Prix,QuantiteEnStock,SeuilAlerte,ImageUrl,EstActif,CategorieId")] Produit produit)
   {
   if (ModelState.IsValid)
     {
        // Vérifier si le code existe déjà
 if (await _context.Produits.AnyAsync(p => p.Code == produit.Code))
 {
              ModelState.AddModelError("Code", "Ce code produit existe déjà.");
    ViewData["CategorieId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom", produit.CategorieId);
  return View(produit);
    }

    produit.DateCreation = DateTime.Now;
    _context.Add(produit);
     await _context.SaveChangesAsync();

  TempData["Success"] = "Produit créé avec succès.";
   return RedirectToAction(nameof(Index));
 }

 ViewData["CategorieId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom", produit.CategorieId);
         return View(produit);
        }

    // GET: Produits/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
  if (id == null)
            {
     return NotFound();
      }

        var produit = await _context.Produits.FindAsync(id);
    if (produit == null)
     {
return NotFound();
        }

   ViewData["CategorieId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom", produit.CategorieId);
          return View(produit);
        }

    // POST: Produits/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Code,Nom,Description,Prix,QuantiteEnStock,SeuilAlerte,ImageUrl,EstActif,CategorieId,DateCreation")] Produit produit)
   {
   if (id != produit.Id)
   {
    return NotFound();
     }

   if (ModelState.IsValid)
   {
                try
  {
     // Vérifier si le code existe déjà pour un autre produit
         if (await _context.Produits.AnyAsync(p => p.Code == produit.Code && p.Id != produit.Id))
        {
             ModelState.AddModelError("Code", "Ce code produit existe déjà.");
         ViewData["CategorieId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom", produit.CategorieId);
        return View(produit);
        }

          produit.DateModification = DateTime.Now;
   _context.Update(produit);
         await _context.SaveChangesAsync();

     TempData["Success"] = "Produit modifié avec succès.";
      }
         catch (DbUpdateConcurrencyException)
 {
       if (!ProduitExists(produit.Id))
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

  ViewData["CategorieId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Nom", produit.CategorieId);
          return View(produit);
        }

     // GET: Produits/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
if (id == null)
          {
            return NotFound();
     }

          var produit = await _context.Produits
       .Include(p => p.Categorie)
     .FirstOrDefaultAsync(m => m.Id == id);

if (produit == null)
          {
  return NotFound();
      }

        return View(produit);
        }

        // POST: Produits/Delete/5
        [HttpPost, ActionName("Delete")]
 [ValidateAntiForgeryToken]
  public async Task<IActionResult> DeleteConfirmed(int id)
        {
   var produit = await _context.Produits.FindAsync(id);
 if (produit != null)
          {
       // Soft delete - désactiver au lieu de supprimer
     produit.EstActif = false;
        _context.Update(produit);
    await _context.SaveChangesAsync();

   TempData["Success"] = "Produit désactivé avec succès.";
 }

return RedirectToAction(nameof(Index));
 }

        private bool ProduitExists(int id)
        {
     return _context.Produits.Any(e => e.Id == id);
        }
    }
}
