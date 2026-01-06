using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Store.Models
{
    /// <summary>
  /// Représente une ligne de détail dans une commande client
   /// </summary>
    public class LigneCommande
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
        [Display(Name = "Sous-total")]
     public decimal SousTotal { get; set; }

   // Clés étrangères
     [Required]
        public int CommandeId { get; set; }

      [Required]
      public int ProduitId { get; set; }

        // Navigation
  [ForeignKey("CommandeId")]
   public virtual Commande Commande { get; set; } = null!;

        [ForeignKey("ProduitId")]
public virtual Produit Produit { get; set; } = null!;
    }
}
