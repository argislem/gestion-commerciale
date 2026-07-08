import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ProduitService } from '../produit';
import { Produit } from '../produit.model';

@Component({
  selector: 'app-produit-detail',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './produit-detail.html',
  styleUrl: './produit-detail.scss'
})
export class ProduitDetail implements OnInit {
  produit = signal<Produit | null>(null);
  errorMessage = signal('');

  constructor(private route: ActivatedRoute, private produitService: ProduitService) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.produitService.getById(id).subscribe({
      next: (data) => this.produit.set(data),
      error: () => this.errorMessage.set('Produit introuvable.')
    });
  }
}