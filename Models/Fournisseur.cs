using System.ComponentModel.DataAnnotations;

namespace Store.Models
{
    /// <summary>
    /// Représente un fournisseur de produits
    /// </summary>
    public class Fournisseur
    {
        [Key]
        public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du fournisseur est obligatoire")]
   [StringLength(200)]
        [Display(Name = "Nom du fournisseur")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Personne de contact")]
        public string? Contact { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Adresse email invalide")]
        [Display(Name = "Email")]
      public string? Email { get; set; }

      [StringLength(20)]
        [Phone(ErrorMessage = "Numéro de téléphone invalide")]
        [Display(Name = "Téléphone")]
    public string? Telephone { get; set; }

      [StringLength(500)]
        [Display(Name = "Adresse")]
        public string? Adresse { get; set; }

        [StringLength(100)]
        [Display(Name = "Ville")]
        public string? Ville { get; set; }

        [StringLength(100)]
        [Display(Name = "Pays")]
        public string? Pays { get; set; }

   [Display(Name = "Fournisseur actif")]
        public bool EstActif { get; set; } = true;

        [Display(Name = "Date de création")]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Navigation
        public virtual ICollection<Achat> Achats { get; set; } = new List<Achat>();
    }
}
