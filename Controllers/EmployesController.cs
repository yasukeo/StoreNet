using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Store.Data;
using Store.Models;

namespace Store.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EmployesController : Controller
    {
        private readonly UserManager<Utilisateur> _userManager;
 private readonly RoleManager<IdentityRole> _roleManager;
        private readonly StoreDbContext _context;

 public EmployesController(
  UserManager<Utilisateur> userManager,
         RoleManager<IdentityRole> roleManager,
          StoreDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        _context = context;
      }

        // GET: Employes
        public async Task<IActionResult> Index()
        {
          var employes = await _userManager.GetUsersInRoleAsync("Employe");
    var admins = await _userManager.GetUsersInRoleAsync("Admin");
  
     var allEmployes = employes.Union(admins).Distinct().ToList();
       return View(allEmployes);
        }

        // GET: Employes/Details/5
   public async Task<IActionResult> Details(string id)
   {
         if (string.IsNullOrEmpty(id))
  {
     return NotFound();
            }

            var employe = await _userManager.FindByIdAsync(id);
            if (employe == null)
 {
      return NotFound();
            }

         ViewData["Roles"] = await _userManager.GetRolesAsync(employe);
 return View(employe);
        }

        // GET: Employes/Create
        public IActionResult Create()
        {
       ViewData["Roles"] = new SelectList(new[] { "Admin", "Employe" });
            return View();
        }

     // POST: Employes/Create
   [HttpPost]
        [ValidateAntiForgeryToken]
      public async Task<IActionResult> Create(string prenom, string nom, string email, string telephone, string poste, string role, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
        ModelState.AddModelError("", "Email et mot de passe sont obligatoires.");
         ViewData["Roles"] = new SelectList(new[] { "Admin", "Employe" });
          return View();
    }

         var employe = new Utilisateur
            {
  UserName = email,
Email = email,
       Prenom = prenom,
       Nom = nom,
            PhoneNumber = telephone,
            Poste = poste,
          DateEmbauche = DateTime.Now,
      EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(employe, password);

            if (result.Succeeded)
            {
  await _userManager.AddToRoleAsync(employe, role);
        TempData["Success"] = "Employé créé avec succès.";
      return RedirectToAction(nameof(Index));
    }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
          }

            ViewData["Roles"] = new SelectList(new[] { "Admin", "Employe" });
            return View();
   }

        // GET: Employes/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
      if (string.IsNullOrEmpty(id))
 {
    return NotFound();
            }

var employe = await _userManager.FindByIdAsync(id);
        if (employe == null)
       {
            return NotFound();
            }

      var roles = await _userManager.GetRolesAsync(employe);
  ViewData["CurrentRole"] = roles.FirstOrDefault();
            ViewData["Roles"] = new SelectList(new[] { "Admin", "Employe" });
    return View(employe);
        }

 // POST: Employes/Edit/5
        [HttpPost]
   [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string prenom, string nom, string telephone, string poste, string role, bool estActif)
        {
var employe = await _userManager.FindByIdAsync(id);
        if (employe == null)
      {
            return NotFound();
  }

     employe.Prenom = prenom;
      employe.Nom = nom;
   employe.PhoneNumber = telephone;
 employe.Poste = poste;
         employe.EstActif = estActif;

            var result = await _userManager.UpdateAsync(employe);

    if (result.Succeeded)
      {
  // Mettre à jour le rôle
var currentRoles = await _userManager.GetRolesAsync(employe);
    await _userManager.RemoveFromRolesAsync(employe, currentRoles);
    await _userManager.AddToRoleAsync(employe, role);

         TempData["Success"] = "Employé modifié avec succès.";
        return RedirectToAction(nameof(Index));
        }

      foreach (var error in result.Errors)
            {
           ModelState.AddModelError("", error.Description);
            }

     ViewData["Roles"] = new SelectList(new[] { "Admin", "Employe" });
            return View(employe);
    }

    // POST: Employes/ToggleActive/5
        [HttpPost]
        [ValidateAntiForgeryToken]
     public async Task<IActionResult> ToggleActive(string id)
        {
 var employe = await _userManager.FindByIdAsync(id);
   if (employe == null)
 {
            return NotFound();
 }

employe.EstActif = !employe.EstActif;
            await _userManager.UpdateAsync(employe);

            TempData["Success"] = employe.EstActif ? "Compte activé." : "Compte désactivé.";
       return RedirectToAction(nameof(Index));
        }
    }
}
