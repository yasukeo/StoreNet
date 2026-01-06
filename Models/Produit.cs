using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Store.Models
{
    /// <summary>
    /// Représente un produit dans le stock du magasin
    /// </summary>
    public class Produit
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le code produit est obligatoire")]
        [StringLength(50)]
        [Display(Name = "Code Produit")]
        public string Code { get; set; } = string.Empty;

      [Required(ErrorMessage = "Le nom du produit est obligatoire")]
     [StringLength(200)]
      [Display(Name = "Nom du produit")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Le prix est obligatoire")]
  [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Prix unitaire")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "La quantité est obligatoire")]
        [Display(Name = "Quantité en stock")]
     [Range(0, int.MaxValue, ErrorMessage = "La quantité ne peut pas être négative")]
        public int QuantiteEnStock { get; set; }

        [Display(Name = "Seuil d'alerte stock")]
        public int SeuilAlerte { get; set; } = 10;

        [Display(Name = "Image du produit")]
        public string? ImageUrl { get; set; }

     [Display(Name = "Produit actif")]
 public bool EstActif { get; set; } = true;

        [Display(Name = "Date de création")]
        public DateTime DateCreation { get; set; } = DateTime.Now;

     [Display(Name = "Dernière mise à jour")]
        public DateTime? DateModification { get; set; }

        // Clé étrangère
   [Display(Name = "Catégorie")]
        public int? CategorieId { get; set; }

   // Navigation
        [ForeignKey("CategorieId")]
        public virtual Categorie? Categorie { get; set; }

        public virtual ICollection<LigneVente> LignesVente { get; set; } = new List<LigneVente>();
        public virtual ICollection<LigneAchat> LignesAchat { get; set; } = new List<LigneAchat>();

        // Propriété calculée pour vérifier le stock faible
        [NotMapped]
        public bool StockFaible => QuantiteEnStock <= SeuilAlerte;

        [NotMapped]
        public bool EnRuptureDeStock => QuantiteEnStock == 0;
    }
}
