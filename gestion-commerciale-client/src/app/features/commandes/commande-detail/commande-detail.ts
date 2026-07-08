import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CommandeService } from '../commande';
import { Commande } from '../commande.model';

@Component({
  selector: 'app-commande-detail',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './commande-detail.html',
  styleUrl: './commande-detail.scss'
})
export class CommandeDetail implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private commandeService = inject(CommandeService);

  commande = signal<Commande | null>(null);
  errorMessage = signal('');

  ngOnInit(): void {
    this.loadCommande();
  }

  loadCommande(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.commandeService.getById(id).subscribe({
      next: (data) => this.commande.set(data),
      error: () => this.errorMessage.set('Commande introuvable.')
    });
  }

  validateCommande(): void {
    const commande = this.commande();
    if (!commande) return;
    if (!confirm('Valider cette commande ? Le stock des produits sera mis à jour.')) return;

    this.commandeService.validate(commande.id).subscribe({
      next: () => this.loadCommande(),
      error: (err: any) => {
        const message = typeof err.error === 'string' ? err.error : 'Impossible de valider cette commande.';
        alert(message);
      }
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