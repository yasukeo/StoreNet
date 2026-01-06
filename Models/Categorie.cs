using System.ComponentModel.DataAnnotations;

namespace Store.Models
{
    /// <summary>
    /// Représente une catégorie de produits dans le magasin
    /// </summary>
    public class Categorie
    {
      [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de la catégorie est obligatoire")]
    [StringLength(100)]
        [Display(Name = "Nom de la catégorie")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Description")]
  public string? Description { get; set; }

        [Display(Name = "Date de création")]
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Navigation
   public virtual ICollection<Produit> Produits { get; set; } = new List<Produit>();
    }
}
