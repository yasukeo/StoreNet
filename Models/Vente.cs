using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Store.Models
{
    /// <summary>
  /// Représente une vente effectuée dans le magasin
    /// </summary>
    public class Vente
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
 [Display(Name = "Numéro de facture")]
        public string NumeroFacture { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Date de vente")]
        public DateTime DateVente { get; set; } = DateTime.Now;

     [Column(TypeName = "decimal(18,2)")]
 [Display(Name = "Montant total")]
        public decimal MontantTotal { get; set; }

 [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Remise")]
        public decimal Remise { get; set; } = 0;

  [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Montant net")]
        public decimal MontantNet { get; set; }

    [Display(Name = "Statut")]
        public StatutVente Statut { get; set; } = StatutVente.Completee;

  [StringLength(500)]
        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        // Clés étrangères
      [Display(Name = "Client")]
        public string? ClientId { get; set; }

        [Display(Name = "Vendeur")]
        public string? VendeurId { get; set; }

        // Navigation
        [ForeignKey("ClientId")]
        public virtual Utilisateur? Client { get; set; }

 [ForeignKey("VendeurId")]
  public virtual Utilisateur? Vendeur { get; set; }

  public virtual ICollection<LigneVente> LignesVente { get; set; } = new List<LigneVente>();
    }

    public enum StatutVente
    {
    [Display(Name = "En attente")]
        EnAttente,
        [Display(Name = "Complétée")]
      Completee,
        [Display(Name = "Annulée")]
        Annulee,
  [Display(Name = "Remboursée")]
      Remboursee
    }
}
