using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Models;
using Store.ViewModels;

namespace Store.Controllers
{
    [Authorize(Roles = "Admin,Employe")]
    public class DashboardController : Controller
    {
     private readonly StoreDbContext _context;

 public DashboardController(StoreDbContext context)
 {
    _context = context;
        }

        public async Task<IActionResult> Index()
        {
    var today = DateTime.Today;
     var startOfMonth = new DateTime(today.Year, today.Month, 1);

    var viewModel = new DashboardViewModel
        {
       // Statistiques produits
       TotalProduits = await _context.Produits.CountAsync(p => p.EstActif),
   ProduitsStockFaible = await _context.Produits.CountAsync(p => p.EstActif && p.QuantiteEnStock > 0 && p.QuantiteEnStock <= p.SeuilAlerte),
ProduitsEnRupture = await _context.Produits.CountAsync(p => p.EstActif && p.QuantiteEnStock == 0),
      TotalCategories = await _context.Categories.CountAsync(),

// Statistiques ventes
   VentesAujourdhui = await _context.Ventes.CountAsync(v => v.DateVente.Date == today && v.Statut == StatutVente.Completee),
   VentesCeMois = await _context.Ventes.CountAsync(v => v.DateVente >= startOfMonth && v.Statut == StatutVente.Completee),
  ChiffreAffairesAujourdhui = await _context.Ventes.Where(v => v.DateVente.Date == today && v.Statut == StatutVente.Completee).SumAsync(v => v.MontantNet),
   ChiffreAffairesCeMois = await _context.Ventes.Where(v => v.DateVente >= startOfMonth && v.Statut == StatutVente.Completee).SumAsync(v => v.MontantNet),

       // Statistiques commandes
      CommandesEnAttente = await _context.Commandes.CountAsync(c => c.Statut == StatutCommande.EnAttente),
        CommandesEnCours = await _context.Commandes.CountAsync(c => c.Statut == StatutCommande.EnPreparation || c.Statut == StatutCommande.Expediee),
 CommandesLivrees = await _context.Commandes.CountAsync(c => c.Statut == StatutCommande.Livree),

// Statistiques achats
  AchatsEnAttente = await _context.Achats.CountAsync(a => a.Statut == StatutAchat.EnAttente || a.Statut == StatutAchat.Commande),
AchatsRecus = await _context.Achats.CountAsync(a => a.Statut == StatutAchat.Recu),

                // Dernières ventes
     DernieresVentes = await _context.Ventes
   .Include(v => v.Client)
 .OrderByDescending(v => v.DateVente)
  .Take(5)
      .Select(v => new VenteRecenteViewModel
     {
    NumeroFacture = v.NumeroFacture,
     DateVente = v.DateVente,
MontantNet = v.MontantNet,
   ClientNom = v.Client != null ? v.Client.NomComplet : "Client anonyme"
         })
    .ToListAsync(),

    // Alertes stock
    AlertesStock = await _context.Produits
            .Where(p => p.EstActif && p.QuantiteEnStock <= p.SeuilAlerte)
      .OrderBy(p => p.QuantiteEnStock)
        .Take(10)
               .Select(p => new NotificationStockViewModel
      {
     ProduitId = p.Id,
         ProduitNom = p.Nom,
    QuantiteEnStock = p.QuantiteEnStock,
         SeuilAlerte = p.SeuilAlerte,
 Type = p.QuantiteEnStock == 0 ? "Rupture" : "Stock faible"
     })
        .ToListAsync()
       };

return View(viewModel);
        }
    }
}
