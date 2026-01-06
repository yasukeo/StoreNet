using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Models;

namespace Store.Controllers
{
  [Authorize(Roles = "Admin,Employe")]
    public class VentesController : Controller
    {
   private readonly StoreDbContext _context;
  private readonly UserManager<Utilisateur> _userManager;

      public VentesController(StoreDbContext context, UserManager<Utilisateur> userManager)
 {
  _context = context;
   _userManager = userManager;
        }

  // GET: Ventes
 public async Task<IActionResult> Index(DateTime? dateDebut, DateTime? dateFin, StatutVente? statut)
      {
   ViewData["DateDebut"] = dateDebut?.ToString("yyyy-MM-dd");
    ViewData["DateFin"] = dateFin?.ToString("yyyy-MM-dd");
    ViewData["Statut"] = statut;

 var ventes = _context.Ventes
       .Include(v => v.Client)
     .Include(v => v.Vendeur)
 .AsQueryable();

     if (dateDebut.HasValue)
    {
  ventes = ventes.Where(v => v.DateVente.Date >= dateDebut.Value.Date);
   }

   if (dateFin.HasValue)
  {
     ventes = ventes.Where(v => v.DateVente.Date <= dateFin.Value.Date);
  }

if (statut.HasValue)
    {
      ventes = ventes.Where(v => v.Statut == statut.Value);
       }

   return View(await ventes.OrderByDescending(v => v.DateVente).ToListAsync());
        }

 // GET: Ventes/Details/5
        public async Task<IActionResult> Details(int? id)
    {
         if (id == null)
    {
          return NotFound();
        }

   var vente = await _context.Ventes
   .Include(v => v.Client)
  .Include(v => v.Vendeur)
  .Include(v => v.LignesVente)
   .ThenInclude(lv => lv.Produit)
     .FirstOrDefaultAsync(m => m.Id == id);

   if (vente == null)
      {
return NotFound();
   }

  return View(vente);
  }

     // GET: Ventes/Create
     public async Task<IActionResult> Create()
        {
ViewData["Produits"] = await _context.Produits
.Where(p => p.EstActif && p.QuantiteEnStock > 0)
    .Select(p => new { p.Id, Display = $"{p.Code} - {p.Nom} (Stock: {p.QuantiteEnStock}) - {p.Prix:C}" })
  .ToListAsync();

    return View();
  }

   // POST: Ventes/Create
   [HttpPost]
        [ValidateAntiForgeryToken]
public async Task<IActionResult> Create(string? clientId, string? notes, int[] produitIds, int[] quantites, decimal[] prixUnitaires, decimal remiseGlobale = 0)
  {
   if (produitIds == null || produitIds.Length == 0)
  {
   ModelState.AddModelError("", "Veuillez ajouter au moins un produit à la vente.");
    return await ReloadCreateView();
            }

 var vendeur = await _userManager.GetUserAsync(User);

   // Créer la vente
var vente = new Vente
         {
       NumeroFacture = GenerateNumeroFacture(),
DateVente = DateTime.Now,
        ClientId = string.IsNullOrEmpty(clientId) ? null : clientId,
        VendeurId = vendeur?.Id,
  Notes = notes,
 Statut = StatutVente.Completee
    };

  decimal montantTotal = 0;

        // Créer les lignes de vente
 for (int i = 0; i < produitIds.Length; i++)
 {
       var produit = await _context.Produits.FindAsync(produitIds[i]);
   if (produit == null || produit.QuantiteEnStock < quantites[i])
       {
         ModelState.AddModelError("", $"Stock insuffisant pour le produit {produit?.Nom ?? "inconnu"}.");
  return await ReloadCreateView();
  }

          var sousTotal = quantites[i] * prixUnitaires[i];
     montantTotal += sousTotal;

              vente.LignesVente.Add(new LigneVente
      {
   ProduitId = produitIds[i],
Quantite = quantites[i],
     PrixUnitaire = prixUnitaires[i],
  SousTotal = sousTotal
          });

      // Mettre à jour le stock
  produit.QuantiteEnStock -= quantites[i];
    produit.DateModification = DateTime.Now;
  }

   vente.MontantTotal = montantTotal;
  vente.Remise = remiseGlobale;
      vente.MontantNet = montantTotal - remiseGlobale;

  _context.Add(vente);
    await _context.SaveChangesAsync();

 TempData["Success"] = $"Vente {vente.NumeroFacture} créée avec succès.";
   return RedirectToAction(nameof(Details), new { id = vente.Id });
        }

        // GET: Ventes/Facture/5
   public async Task<IActionResult> Facture(int? id)
     {
    if (id == null)
  {
  return NotFound();
   }

   var vente = await _context.Ventes
   .Include(v => v.Client)
       .Include(v => v.Vendeur)
  .Include(v => v.LignesVente)
       .ThenInclude(lv => lv.Produit)
   .FirstOrDefaultAsync(m => m.Id == id);

if (vente == null)
       {
            return NotFound();
     }

      return View(vente);
        }

  private string GenerateNumeroFacture()
 {
       var date = DateTime.Now;
     var count = _context.Ventes.Count(v => v.DateVente.Date == date.Date) + 1;
   return $"FAC-{date:yyyyMMdd}-{count:D4}";
     }

        private async Task<IActionResult> ReloadCreateView()
  {
 ViewData["Produits"] = await _context.Produits
.Where(p => p.EstActif && p.QuantiteEnStock > 0)
.Select(p => new { p.Id, Display = $"{p.Code} - {p.Nom} (Stock: {p.QuantiteEnStock}) - {p.Prix:C}" })
  .ToListAsync();

     return View("Create");
        }
    }
}
