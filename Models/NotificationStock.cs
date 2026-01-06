using System.ComponentModel.DataAnnotations;

namespace Store.Models
{
    /// <summary>
    /// Modèle pour les notifications de stock
    /// </summary>
 public class NotificationStock
    {
        [Key]
    public int Id { get; set; }

      [Required]
     [Display(Name = "Message")]
  public string Message { get; set; } = string.Empty;

  [Display(Name = "Type de notification")]
     public TypeNotification Type { get; set; }

      [Display(Name = "Date de création")]
       public DateTime DateCreation { get; set; } = DateTime.Now;

        [Display(Name = "Lue")]
 public bool EstLue { get; set; } = false;

        // Clé étrangère
        public int ProduitId { get; set; }

     // Navigation
    public virtual Produit Produit { get; set; } = null!;
    }

    public enum TypeNotification
    {
     [Display(Name = "Stock faible")]
        StockFaible,
        [Display(Name = "Rupture de stock")]
    RuptureStock,
   [Display(Name = "Stock réapprovisionné")]
       StockReapprovisionne
    }
}
