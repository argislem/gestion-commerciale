import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormArray, Validators } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { CommandeService } from '../commande';
import { ClientService } from '../../clients/client';
import { ProduitService } from '../../produits/produit';
import { Client } from '../../clients/client.model';
import { Produit } from '../../produits/produit.model';

@Component({
  selector: 'app-commande-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './commande-form.html',
  styleUrl: './commande-form.scss'
})
export class CommandeForm implements OnInit {
  private fb = inject(FormBuilder);
  private commandeService = inject(CommandeService);
  private clientService = inject(ClientService);
  private produitService = inject(ProduitService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  commandeId: number | null = null;
  isEditMode = signal(false);
  isSaving = signal(false);
  errorMessage = signal('');

  clients = signal<Client[]>([]);
  produits = signal<Produit[]>([]);

  form = this.fb.nonNullable.group({
    clientId: [0, [Validators.required, Validators.min(1)]],
    lignes: this.fb.array([this.createLigneGroup()])
  });

  get lignes(): FormArray {
    return this.form.get('lignes') as FormArray;
  }

  ngOnInit(): void {
    this.clientService.getAll().subscribe(data => this.clients.set(data));
    this.produitService.getAll().subscribe(data => this.produits.set(data));

    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.commandeId = +idParam;
      this.isEditMode.set(true);

      this.commandeService.getById(this.commandeId).subscribe({
        next: (commande) => {
          this.lignes.clear();
          commande.lignes.forEach(l => {
            this.lignes.push(this.createLigneGroup(l.produitId, l.quantite));
          });
          this.form.patchValue({ clientId: commande.clientId });
        },
        error: () => this.errorMessage.set('Commande introuvable.')
      });
    }
  }

  createLigneGroup(produitId: number = 0, quantite: number = 1) {
    return this.fb.nonNullable.group({
      produitId: [produitId, [Validators.required, Validators.min(1)]],
      quantite: [quantite, [Validators.required, Validators.min(1)]]
    });
  }

  addLigne(): void {
    this.lignes.push(this.createLigneGroup());
  }

  removeLigne(index: number): void {
    if (this.lignes.length > 1) {
      this.lignes.removeAt(index);
    }
  }

  produitById(id: number): Produit | undefined {
    return this.produits().find(p => p.id === Number(id));
  }

  ligneTotal(index: number): number {
    const ligne = this.lignes.at(index).value;
    const produit = this.produitById(ligne.produitId);
    if (!produit) return 0;
    return produit.prixHT * Number(ligne.quantite || 0);
  }

  totalHT(): number {
    return this.lignes.controls.reduce((sum: number, _, i) => sum + this.ligneTotal(i), 0);
  }

  totalTTC(): number {
    return Math.round(this.totalHT() * 1.19 * 100) / 100;
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set('');

    const raw = this.form.getRawValue();
    const payload = {
      clientId: Number(raw.clientId),
      lignes: raw.lignes.map(l => ({
        produitId: Number(l.produitId),
        quantite: Number(l.quantite)
      }))
    };

    if (this.isEditMode() && this.commandeId) {
      this.commandeService.update(this.commandeId, payload).subscribe({
        next: () => this.router.navigate(['/commandes']),
        error: (err: any) => this.handleError(err)
      });
    } else {
      this.commandeService.create(payload).subscribe({
        next: () => this.router.navigate(['/commandes']),
        error: (err: any) => this.handleError(err)
      });
    }
  }

  private handleError(err: any): void {
    const message = typeof err.error === 'string' ? err.error : (err.error?.message ?? 'Une erreur est survenue.');
    this.errorMessage.set(message);
    this.isSaving.set(false);
  }
}