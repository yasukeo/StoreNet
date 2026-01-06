using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Models;

namespace Store.Controllers
{
    [Authorize(Roles = "Admin,Employe")]
    public class AchatsController : Controller
    {
  private readonly StoreDbContext _context;

  public AchatsController(StoreDbContext context)
{
     _context = context;
        }

   // GET: Achats
 public async Task<IActionResult> Index(StatutAchat? statut)
   {
     ViewData["Statut"] = statut;

      var achats = _context.Achats
    .Include(a => a.Fournisseur)
  .AsQueryable();

     if (statut.HasValue)
   {
   achats = achats.Where(a => a.Statut == statut.Value);
       }

 return View(await achats.OrderByDescending(a => a.DateCommande).ToListAsync());
      }

    // GET: Achats/Details/5
        public async Task<IActionResult> Details(int? id)
     {
    if (id == null)
    {
        return NotFound();
  }

          var achat = await _context.Achats
  .Include(a => a.Fournisseur)
     .Include(a => a.LignesAchat)
       .ThenInclude(la => la.Produit)
 .FirstOrDefaultAsync(m => m.Id == id);

     if (achat == null)
      {
     return NotFound();
   }

 return View(achat);
        }

 // GET: Achats/Create
        public async Task<IActionResult> Create()
        {
  ViewData["FournisseurId"] = new SelectList(
  await _context.Fournisseurs.Where(f => f.EstActif).ToListAsync(), 
      "Id", "Nom");
 ViewData["Produits"] = await _context.Produits
   .Where(p => p.EstActif)
    .Select(p => new { p.Id, Display = $"{p.Code} - {p.Nom}" })
      .ToListAsync();

return View();
  }

   // POST: Achats/Create
        [HttpPost]
   [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int fournisseurId, string? notes, int[] produitIds, int[] quantites, decimal[] prixUnitaires)
     {
      if (produitIds == null || produitIds.Length == 0)
  {
           ModelState.AddModelError("", "Veuillez ajouter au moins un produit à la commande.");
     return await ReloadCreateView();
   }

        var achat = new Achat
   {
     NumeroCommande = GenerateNumeroCommande(),
DateCommande = DateTime.Now,
  FournisseurId = fournisseurId,
   Notes = notes,
   Statut = StatutAchat.EnAttente
  };

     decimal montantTotal = 0;

for (int i = 0; i < produitIds.Length; i++)
 {
          var sousTotal = quantites[i] * prixUnitaires[i];
   montantTotal += sousTotal;

  achat.LignesAchat.Add(new LigneAchat
        {
     ProduitId = produitIds[i],
     QuantiteCommandee = quantites[i],
   PrixUnitaire = prixUnitaires[i],
     SousTotal = sousTotal
  });
     }

     achat.MontantTotal = montantTotal;

  _context.Add(achat);
     await _context.SaveChangesAsync();

         TempData["Success"] = $"Commande {achat.NumeroCommande} créée avec succès.";
       return RedirectToAction(nameof(Index));
        }

     // POST: Achats/UpdateStatut/5
        [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> UpdateStatut(int id, StatutAchat nouveauStatut)
     {
          var achat = await _context.Achats
   .Include(a => a.LignesAchat)
   .FirstOrDefaultAsync(a => a.Id == id);

  if (achat == null)
 {
            return NotFound();
  }

     achat.Statut = nouveauStatut;

    // Si la commande est reçue, mettre à jour le stock
 if (nouveauStatut == StatutAchat.Recu)
     {
    achat.DateReception = DateTime.Now;

     foreach (var ligne in achat.LignesAchat)
      {
         var produit = await _context.Produits.FindAsync(ligne.ProduitId);
         if (produit != null)
    {
          ligne.QuantiteRecue = ligne.QuantiteCommandee;
    produit.QuantiteEnStock += ligne.QuantiteCommandee;
  produit.DateModification = DateTime.Now;
    }
}
 }

   await _context.SaveChangesAsync();
    TempData["Success"] = "Statut de la commande mis à jour.";
 return RedirectToAction(nameof(Details), new { id });
      }

     private string GenerateNumeroCommande()
 {
   var date = DateTime.Now;
      var count = _context.Achats.Count(a => a.DateCommande.Date == date.Date) + 1;
     return $"ACH-{date:yyyyMMdd}-{count:D4}";
   }

   private async Task<IActionResult> ReloadCreateView()
  {
   ViewData["FournisseurId"] = new SelectList(
    await _context.Fournisseurs.Where(f => f.EstActif).ToListAsync(),
   "Id", "Nom");
     ViewData["Produits"] = await _context.Produits
     .Where(p => p.EstActif)
    .Select(p => new { p.Id, Display = $"{p.Code} - {p.Nom}" })
      .ToListAsync();

 return View("Create");
        }
    }
}
