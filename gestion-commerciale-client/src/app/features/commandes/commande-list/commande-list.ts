import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { CommandeService } from '../commande';
import { Commande } from '../commande.model';

@Component({
  selector: 'app-commande-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './commande-list.html',
  styleUrl: './commande-list.scss'
})
export class CommandeList implements OnInit {
  commandes = signal<Commande[]>([]);
  isLoading = signal(true);
  errorMessage = signal('');

  constructor(private commandeService: CommandeService) {}

  ngOnInit(): void {
    this.loadCommandes();
  }

  loadCommandes(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.commandeService.getAll().subscribe({
      next: (data) => {
        this.commandes.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Impossible de charger les commandes.');
        this.isLoading.set(false);
      }
    });
  }

  validateCommande(id: number): void {
    if (!confirm('Valider cette commande ? Le stock des produits sera mis à jour.')) return;

    this.commandeService.validate(id).subscribe({
      next: () => this.loadCommandes(),
      error: (err) => alert(err.error?.message ?? 'Impossible de valider cette commande.')
    });
  }

  deleteCommande(id: number): void {
    if (!confirm('Supprimer cette commande ?')) return;

    this.commandeService.delete(id).subscribe({
      next: () => this.commandes.set(this.commandes().filter(c => c.id !== id)),
      error: (err) => alert(err.error?.message ?? 'Impossible de supprimer cette commande.')
    });
  }

  statutClass(statut: string): string {
    switch (statut) {
      case 'Validée': return 'badge--success';
      case 'Annulée': return 'badge--danger';
      default: return 'badge--warning';
    }
  }
}