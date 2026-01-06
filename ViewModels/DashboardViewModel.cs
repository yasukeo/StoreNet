namespace Store.ViewModels
{
  /// <summary>
/// ViewModel pour le dashboard administrateur
    /// </summary>
    public class DashboardViewModel
    {
   // Statistiques générales
        public int TotalProduits { get; set; }
   public int ProduitsStockFaible { get; set; }
        public int ProduitsEnRupture { get; set; }
        public int TotalCategories { get; set; }

      // Statistiques des ventes
   public int VentesAujourdhui { get; set; }
      public int VentesCeMois { get; set; }
        public decimal ChiffreAffairesAujourdhui { get; set; }
    public decimal ChiffreAffairesCeMois { get; set; }

        // Statistiques des commandes
      public int CommandesEnAttente { get; set; }
   public int CommandesEnCours { get; set; }
 public int CommandesLivrees { get; set; }

        // Statistiques des achats
    public int AchatsEnAttente { get; set; }
        public int AchatsRecus { get; set; }

        // Statistiques des utilisateurs
    public int TotalClients { get; set; }
    public int TotalEmployes { get; set; }
     public int NouveauxClientsAujourdhui { get; set; }

// Dernières activités
    public List<VenteRecenteViewModel> DernieresVentes { get; set; } = new();
   public List<CommandeRecenteViewModel> DernieresCommandes { get; set; } = new();
      public List<NotificationStockViewModel> AlertesStock { get; set; } = new();
    }

    public class VenteRecenteViewModel
 {
        public string NumeroFacture { get; set; } = string.Empty;
        public DateTime DateVente { get; set; }
    public decimal MontantNet { get; set; }
     public string ClientNom { get; set; } = string.Empty;
    }

public class CommandeRecenteViewModel
    {
     public string NumeroCommande { get; set; } = string.Empty;
 public DateTime DateCommande { get; set; }
        public decimal MontantTotal { get; set; }
  public string ClientNom { get; set; } = string.Empty;
  public string Statut { get; set; } = string.Empty;
    }

    public class NotificationStockViewModel
    {
  public int ProduitId { get; set; }
  public string ProduitNom { get; set; } = string.Empty;
      public int QuantiteEnStock { get; set; }
      public int SeuilAlerte { get; set; }
  public string Type { get; set; } = string.Empty;
    }
}
