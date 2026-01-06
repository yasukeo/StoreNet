using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Store.Models
{
    /// <summary>
    /// Représente un utilisateur du système (Client, Employé ou Admin)
    /// Hérite de IdentityUser pour la gestion de l'authentification
    /// </summary>
  public class Utilisateur : IdentityUser
    {
    [Required(ErrorMessage = "Le prénom est obligatoire")]
      [StringLength(100)]
       [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est obligatoire")]
   [StringLength(100)]
      [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(500)]
  [Display(Name = "Adresse")]
        public string? Adresse { get; set; }

        [StringLength(100)]
    [Display(Name = "Ville")]
      public string? Ville { get; set; }

     [StringLength(20)]
        [Display(Name = "Code Postal")]
  public string? CodePostal { get; set; }

        [Display(Name = "Date d'inscription")]
        public DateTime DateInscription { get; set; } = DateTime.Now;

    [Display(Name = "Compte actif")]
        public bool EstActif { get; set; } = true;

        // Pour les employés
        [StringLength(100)]
        [Display(Name = "Poste")]
        public string? Poste { get; set; }

        [Display(Name = "Date d'embauche")]
 public DateTime? DateEmbauche { get; set; }

    // Navigation
        public virtual ICollection<Vente> Ventes { get; set; } = new List<Vente>();
        public virtual ICollection<Commande> Commandes { get; set; } = new List<Commande>();

        // Propriété calculée pour le nom complet
    public string NomComplet => $"{Prenom} {Nom}";
}
}
