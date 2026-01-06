using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Models;

namespace Store.Controllers
{
    [Authorize]
  public class CommandesController : Controller
    {
        private readonly StoreDbContext _context;
   private readonly UserManager<Utilisateur> _userManager;

  public CommandesController(StoreDbContext context, UserManager<Utilisateur> userManager)
        {
     _context = context;
    _userManager = userManager;
        }

    // GET: Commandes (pour Admin/Employé - toutes les commandes)
      [Authorize(Roles = "Admin,Employe")]
 public async Task<IActionResult> Index(StatutCommande? statut)
        {
  ViewData["Statut"] = statut;

      var commandes = _context.Commandes
        .Include(c => c.Client)
.AsQueryable();

   if (statut.HasValue)
   {
commandes = commandes.Where(c => c.Statut == statut.Value);
   }

  return View(await commandes.OrderByDescending(c => c.DateCommande).ToListAsync());
        }

     // GET: Commandes/MesCommandes (pour les clients)
        public async Task<IActionResult> MesCommandes()
        {
    var user = await _userManager.GetUserAsync(User);
        if (user == null)
 {
       return RedirectToAction("Login", "Account");
   }

     var commandes = await _context.Commandes
          .Where(c => c.ClientId == user.Id)
      .OrderByDescending(c => c.DateCommande)
    .ToListAsync();

  return View(commandes);
  }

// GET: Commandes/Details/5
        public async Task<IActionResult> Details(int? id)
  {
   if (id == null)
      {
    return NotFound();
 }

   var commande = await _context.Commandes
     .Include(c => c.Client)
  .Include(c => c.LignesCommande)
  .ThenInclude(lc => lc.Produit)
       .FirstOrDefaultAsync(m => m.Id == id);

            if (commande == null)
    {
   return NotFound();
            }

  // Vérifier que le client peut voir sa propre commande
   var user = await _userManager.GetUserAsync(User);
  if (user != null && !User.IsInRole("Admin") && !User.IsInRole("Employe"))
         {
      if (commande.ClientId != user.Id)
     {
   return Forbid();
    }
    }

        return View(commande);
     }

        // POST: Commandes/UpdateStatut/5 (Admin/Employé uniquement)
        [HttpPost]
        [ValidateAntiForgeryToken]
 [Authorize(Roles = "Admin,Employe")]
   public async Task<IActionResult> UpdateStatut(int id, StatutCommande nouveauStatut)
        {
var commande = await _context.Commandes.FindAsync(id);
         if (commande == null)
 {
  return NotFound();
  }

   commande.Statut = nouveauStatut;

   if (nouveauStatut == StatutCommande.Livree)
 {
     commande.DateLivraisonEffective = DateTime.Now;
      }

      await _context.SaveChangesAsync();
         TempData["Success"] = "Statut de la commande mis à jour.";
       return RedirectToAction(nameof(Details), new { id });
      }

        // POST: Commandes/Annuler/5
 [HttpPost]
   [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id)
        {
   var commande = await _context.Commandes
  .Include(c => c.LignesCommande)
  .FirstOrDefaultAsync(c => c.Id == id);

            if (commande == null)
  {
    return NotFound();
        }

   // Vérifier les droits
  var user = await _userManager.GetUserAsync(User);
       if (user != null && !User.IsInRole("Admin") && !User.IsInRole("Employe"))
   {
                if (commande.ClientId != user.Id)
                {
           return Forbid();
   }
      }

      // On ne peut annuler que les commandes en attente ou confirmées
        if (commande.Statut != StatutCommande.EnAttente && commande.Statut != StatutCommande.Confirmee)
   {
         TempData["Error"] = "Cette commande ne peut plus être annulée.";
    return RedirectToAction(nameof(Details), new { id });
 }

  // Remettre les produits en stock
        foreach (var ligne in commande.LignesCommande)
  {
    var produit = await _context.Produits.FindAsync(ligne.ProduitId);
         if (produit != null)
       {
       produit.QuantiteEnStock += ligne.Quantite;
   }
 }

 commande.Statut = StatutCommande.Annulee;
      await _context.SaveChangesAsync();

  TempData["Success"] = "Commande annulée avec succès.";
  return RedirectToAction(nameof(Details), new { id });
}
    }
}
