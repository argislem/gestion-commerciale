import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ProduitService } from '../produit';
import { Produit } from '../produit.model';

@Component({
  selector: 'app-produit-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './produit-list.html',
  styleUrl: './produit-list.scss'
})
export class ProduitList implements OnInit {
  produits = signal<Produit[]>([]);
  isLoading = signal(true);
  errorMessage = signal('');

  constructor(private produitService: ProduitService) {}

  ngOnInit(): void {
    this.loadProduits();
  }

  loadProduits(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.produitService.getAll().subscribe({
      next: (data) => {
        this.produits.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Impossible de charger les produits.');
        this.isLoading.set(false);
      }
    });
  }

  deleteProduit(id: number): void {
    if (!confirm('Supprimer ce produit ?')) return;

    this.produitService.delete(id).subscribe({
      next: () => {
        this.produits.set(this.produits().filter(p => p.id !== id));
      },
      error: () => {
        alert('Impossible de supprimer ce produit (il est peut-être utilisé dans une commande).');
      }
    });
  }

  stockClass(stock: number): string {
    if (stock === 0) return 'badge--danger';
    if (stock <= 5) return 'badge--warning';
    return 'badge--success';
  }
}