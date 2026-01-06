using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Store.Models;
using Store.ViewModels;

namespace Store.Controllers
{
    public class AccountController : Controller
  {
        private readonly UserManager<Utilisateur> _userManager;
        private readonly SignInManager<Utilisateur> _signInManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
   UserManager<Utilisateur> userManager,
  SignInManager<Utilisateur> signInManager,
    ILogger<AccountController> logger)
        {
            _userManager = userManager;
     _signInManager = signInManager;
        _logger = logger;
        }

       // GET: /Account/Login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
ViewData["ReturnUrl"] = returnUrl;
       return View();
        }

 // POST: /Account/Login
   [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
        ViewData["ReturnUrl"] = returnUrl;

  if (ModelState.IsValid)
     {
var result = await _signInManager.PasswordSignInAsync(
 model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

   if (result.Succeeded)
         {
  _logger.LogInformation("Utilisateur connecté.");

     var user = await _userManager.FindByEmailAsync(model.Email);
     if (user != null)
      {
          var roles = await _userManager.GetRolesAsync(user);

    // Redirection basée sur le rôle
      if (roles.Contains("Admin") || roles.Contains("Employe"))
     {
             return RedirectToAction("Index", "Dashboard");
       }
   }

           return RedirectToLocal(returnUrl);
   }
      else
  {
         ModelState.AddModelError(string.Empty, "Email ou mot de passe incorrect.");
   return View(model);
 }
 }

    return View(model);
        }

    // GET: /Account/Register
  [HttpGet]
        public IActionResult Register()
     {
     return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
   public async Task<IActionResult> Register(RegisterViewModel model)
        {
 if (ModelState.IsValid)
            {
   var user = new Utilisateur
 {
             UserName = model.Email,
         Email = model.Email,
            Prenom = model.Prenom,
     Nom = model.Nom,
       PhoneNumber = model.Telephone,
      Adresse = model.Adresse,
    Ville = model.Ville,
        CodePostal = model.CodePostal,
EmailConfirmed = true
   };

     var result = await _userManager.CreateAsync(user, model.Password);

          if (result.Succeeded)
       {
        // Attribuer le rôle Client par défaut
     await _userManager.AddToRoleAsync(user, "Client");

   _logger.LogInformation("Nouvel utilisateur créé.");

     await _signInManager.SignInAsync(user, isPersistent: false);
      return RedirectToAction("Index", "Home");
                }

              foreach (var error in result.Errors)
    {
     ModelState.AddModelError(string.Empty, error.Description);
             }
}

    return View(model);
        }

        // POST: /Account/Logout
  [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
         await _signInManager.SignOutAsync();
          _logger.LogInformation("Utilisateur déconnecté.");
            return RedirectToAction("Index", "Home");
        }

      // GET: /Account/AccessDenied
    [HttpGet]
        public IActionResult AccessDenied()
    {
    return View();
        }

       private IActionResult RedirectToLocal(string? returnUrl)
        {
          if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
    return Redirect(returnUrl);
    }
          else
  {
         return RedirectToAction("Index", "Home");
          }
      }
    }
}
