using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Store.Models
{
    /// <summary>
    /// Représente une commande passée par un client
    /// </summary>
    public class Commande
    {
     [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Numéro de commande")]
   public string NumeroCommande { get; set; } = string.Empty;

  [Required]
        [Display(Name = "Date de commande")]
    public DateTime DateCommande { get; set; } = DateTime.Now;

   [Display(Name = "Date de livraison prévue")]
        public DateTime? DateLivraisonPrevue { get; set; }

        [Display(Name = "Date de livraison effective")]
      public DateTime? DateLivraisonEffective { get; set; }

        [Column(TypeName = "decimal(18,2)")]
   [Display(Name = "Montant total")]
      public decimal MontantTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
      [Display(Name = "Frais de livraison")]
   public decimal FraisLivraison { get; set; } = 0;

        [Display(Name = "Statut")]
        public StatutCommande Statut { get; set; } = StatutCommande.EnAttente;

 [StringLength(500)]
      [Display(Name = "Adresse de livraison")]
   public string? AdresseLivraison { get; set; }

        [StringLength(500)]
        [Display(Name = "Notes")]
public string? Notes { get; set; }

        // Clé étrangère
      [Required]
        [Display(Name = "Client")]
      public string ClientId { get; set; } = string.Empty;

        // Navigation
   [ForeignKey("ClientId")]
        public virtual Utilisateur Client { get; set; } = null!;

public virtual ICollection<LigneCommande> LignesCommande { get; set; } = new List<LigneCommande>();
    }

    public enum StatutCommande
    {
    [Display(Name = "En attente")]
        EnAttente,
    [Display(Name = "Confirmée")]
 Confirmee,
      [Display(Name = "En préparation")]
        EnPreparation,
 [Display(Name = "Expédiée")]
        Expediee,
    [Display(Name = "Livrée")]
      Livree,
   [Display(Name = "Annulée")]
        Annulee,
        [Display(Name = "Retournée")]
  Retournee
    }
}
