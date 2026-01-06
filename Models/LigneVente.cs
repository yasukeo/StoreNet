using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Store.Models
{
    /// <summary>
    /// Représente une ligne de détail dans une vente
    /// </summary>
    public class LigneVente
    {
        [Key]
        public int Id { get; set; }

  [Required]
        [Display(Name = "Quantité")]
        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être au moins 1")]
   public int Quantite { get; set; }

    [Required]
      [Column(TypeName = "decimal(18,2)")]
[Display(Name = "Prix unitaire")]
public decimal PrixUnitaire { get; set; }

  [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Remise")]
        public decimal Remise { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Sous-total")]
        public decimal SousTotal { get; set; }

        // Clés étrangères
   [Required]
        public int VenteId { get; set; }

        [Required]
     public int ProduitId { get; set; }

        // Navigation
    [ForeignKey("VenteId")]
  public virtual Vente Vente { get; set; } = null!;

        [ForeignKey("ProduitId")]
        public virtual Produit Produit { get; set; } = null!;
    }
}
