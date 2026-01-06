using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Models;

namespace Store.Controllers
{
    /// <summary>
    /// Contrôleur pour la boutique côté client
    /// </summary>
    public class BoutiqueController : Controller
    {
        private readonly StoreDbContext _context;
        private readonly UserManager<Utilisateur> _userManager;

public BoutiqueController(StoreDbContext context, UserManager<Utilisateur> userManager)
     {
            _context = context;
            _userManager = userManager;
        }

        // GET: Boutique
        public async Task<IActionResult> Index(string? search, int? categorieId, string? tri)
      {
        ViewData["Search"] = search;
  ViewData["CategorieId"] = categorieId;
      ViewData["Tri"] = tri;
   ViewData["Categories"] = await _context.Categories.ToListAsync();

          var produits = _context.Produits
       .Include(p => p.Categorie)
   .Where(p => p.EstActif && p.QuantiteEnStock > 0)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
          {
                produits = produits.Where(p => p.Nom.Contains(search) || p.Description!.Contains(search));
            }

 if (categorieId.HasValue)
      {
  produits = produits.Where(p => p.CategorieId == categorieId);
        }

          produits = tri switch
 {
     "prix_asc" => produits.OrderBy(p => p.Prix),
      "prix_desc" => produits.OrderByDescending(p => p.Prix),
              "nom" => produits.OrderBy(p => p.Nom),
         _ => produits.OrderByDescending(p => p.DateCreation)
        };

  return View(await produits.ToListAsync());
        }

  // GET: Boutique/Details/5
        public async Task<IActionResult> Details(int? id)
 {
  if (id == null)
          {
      return NotFound();
}

var produit = await _context.Produits
                .Include(p => p.Categorie)
                .FirstOrDefaultAsync(m => m.Id == id && m.EstActif);

       if (produit == null)
{
        return NotFound();
        }

   // Produits similaires (même catégorie)
  ViewData["ProduitsSimilaires"] = await _context.Produits
.Where(p => p.CategorieId == produit.CategorieId && p.Id != produit.Id && p.EstActif && p.QuantiteEnStock > 0)
     .Take(4)
     .ToListAsync();

   return View(produit);
  }

        // POST: Boutique/Commander
        [HttpPost]
        [ValidateAntiForgeryToken]
   [Authorize]
        public async Task<IActionResult> Commander(int produitId, int quantite)
        {
      var user = await _userManager.GetUserAsync(User);
 if (user == null)
            {
     return RedirectToAction("Login", "Account");
      }

var produit = await _context.Produits.FindAsync(produitId);
 if (produit == null || !produit.EstActif)
            {
                TempData["Error"] = "Produit non disponible.";
      return RedirectToAction(nameof(Index));
          }

      if (produit.QuantiteEnStock < quantite)
     {
        TempData["Error"] = "Stock insuffisant.";
    return RedirectToAction(nameof(Details), new { id = produitId });
        }

        // Créer la commande
            var commande = new Commande
      {
                NumeroCommande = GenerateNumeroCommande(),
    DateCommande = DateTime.Now,
                ClientId = user.Id,
  AdresseLivraison = $"{user.Adresse}, {user.CodePostal} {user.Ville}",
     Statut = StatutCommande.EnAttente,
          DateLivraisonPrevue = DateTime.Now.AddDays(5)
            };

            var sousTotal = quantite * produit.Prix;
 commande.LignesCommande.Add(new LigneCommande
            {
        ProduitId = produitId,
             Quantite = quantite,
                PrixUnitaire = produit.Prix,
        SousTotal = sousTotal
       });

         commande.MontantTotal = sousTotal + commande.FraisLivraison;

 // Mettre à jour le stock
            produit.QuantiteEnStock -= quantite;
       produit.DateModification = DateTime.Now;

      _context.Add(commande);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Commande {commande.NumeroCommande} passée avec succès!";
  return RedirectToAction("Details", "Commandes", new { id = commande.Id });
        }

        private string GenerateNumeroCommande()
  {
            var date = DateTime.Now;
    var count = _context.Commandes.Count(c => c.DateCommande.Date == date.Date) + 1;
            return $"CMD-{date:yyyyMMdd}-{count:D4}";
        }
    }
}
