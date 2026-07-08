export interface LigneCommande {
  produitId: number;
  produitNom: string;
  quantite: number;
  prixUnitaire: number;
  totalLigne: number;
}

export interface Commande {
  id: number;
  numeroCommande: string;
  dateCommande: string;
  statut: 'Brouillon' | 'Validée' | 'Annulée';
  clientId: number;
  clientNom: string;
  totalHT: number;
  totalTTC: number;
  lignes: LigneCommande[];
}

// Utilisé pour la création/modification (ce que le back-end attend en entrée)
export interface CommandeInput {
  clientId: number;
  lignes: { produitId: number; quantite: number }[];
}