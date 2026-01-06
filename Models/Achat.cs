using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Store.Models
{
    /// <summary>
    /// Représente un achat auprès d'un fournisseur
    /// </summary>
    public class Achat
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

        [Display(Name = "Date de réception")]
        public DateTime? DateReception { get; set; }

 [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Montant total")]
        public decimal MontantTotal { get; set; }

     [Display(Name = "Statut")]
   public StatutAchat Statut { get; set; } = StatutAchat.EnAttente;

     [StringLength(500)]
        [Display(Name = "Notes")]
        public string? Notes { get; set; }

      // Clé étrangère
     [Required]
        [Display(Name = "Fournisseur")]
  public int FournisseurId { get; set; }

        // Navigation
        [ForeignKey("FournisseurId")]
        public virtual Fournisseur Fournisseur { get; set; } = null!;

        public virtual ICollection<LigneAchat> LignesAchat { get; set; } = new List<LigneAchat>();
    }

    public enum StatutAchat
    {
     [Display(Name = "En attente")]
        EnAttente,
  [Display(Name = "Commandé")]
        Commande,
     [Display(Name = "Expédié")]
       Expedie,
        [Display(Name = "Reçu")]
     Recu,
        [Display(Name = "Annulé")]
        Annule,
        [Display(Name = "Retourné")]
        Retourne
    }
}
