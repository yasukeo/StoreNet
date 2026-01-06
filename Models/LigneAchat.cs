using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Store.Models
{
    /// <summary>
    /// Représente une ligne de détail dans un achat
    /// </summary>
    public class LigneAchat
    {
        [Key]
     public int Id { get; set; }

        [Required]
        [Display(Name = "Quantité commandée")]
    [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être au moins 1")]
        public int QuantiteCommandee { get; set; }

        [Display(Name = "Quantité reçue")]
        public int QuantiteRecue { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Prix unitaire")]
        public decimal PrixUnitaire { get; set; }

   [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Sous-total")]
  public decimal SousTotal { get; set; }

     // Clés étrangères
        [Required]
       public int AchatId { get; set; }

   [Required]
      public int ProduitId { get; set; }

 // Navigation
        [ForeignKey("AchatId")]
        public virtual Achat Achat { get; set; } = null!;

        [ForeignKey("ProduitId")]
  public virtual Produit Produit { get; set; } = null!;
    }
}
