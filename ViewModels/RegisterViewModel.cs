using System.ComponentModel.DataAnnotations;

namespace Store.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Le prénom est obligatoire")]
     [StringLength(100)]
       [Display(Name = "Prénom")]
    public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est obligatoire")]
 [StringLength(100)]
     [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire")]
      [EmailAddress(ErrorMessage = "Adresse email invalide")]
  [Display(Name = "Email")]
  public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Numéro de téléphone invalide")]
        [Display(Name = "Téléphone")]
      public string? Telephone { get; set; }

        [StringLength(500)]
   [Display(Name = "Adresse")]
   public string? Adresse { get; set; }

        [StringLength(100)]
      [Display(Name = "Ville")]
        public string? Ville { get; set; }

   [StringLength(20)]
        [Display(Name = "Code Postal")]
        public string? CodePostal { get; set; }

   [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères")]
        [DataType(DataType.Password)]
   [Display(Name = "Mot de passe")]
   public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
  [Display(Name = "Confirmer le mot de passe")]
        [Compare("Password", ErrorMessage = "Les mots de passe ne correspondent pas")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
