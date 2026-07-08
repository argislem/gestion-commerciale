import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { ProduitService } from '../produit';

@Component({
  selector: 'app-produit-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './produit-form.html',
  styleUrl: './produit-form.scss'
})
export class ProduitForm implements OnInit {
  private fb = inject(FormBuilder);
  private produitService = inject(ProduitService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  produitId: number | null = null;
  isEditMode = signal(false);
  isSaving = signal(false);
  errorMessage = signal('');

  form = this.fb.nonNullable.group({
    reference: ['', [Validators.required, Validators.maxLength(50)]],
    nom: ['', [Validators.required, Validators.maxLength(100)]],
    description: [''],
    prixHT: [0, [Validators.required, Validators.min(0)]],
    stock: [0, [Validators.required, Validators.min(0)]]
  });

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.produitId = +idParam;
      this.isEditMode.set(true);
      this.produitService.getById(this.produitId).subscribe({
        next: (produit) => this.form.patchValue(produit),
        error: () => this.errorMessage.set('Produit introuvable.')
      });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set('');
    const value = this.form.getRawValue();

    if (this.isEditMode() && this.produitId) {
      this.produitService.update(this.produitId, value).subscribe({
        next: () => this.router.navigate(['/produits']),
        error: (err: any) => this.handleError(err)
      });
    } else {
      this.produitService.create(value).subscribe({
        next: () => this.router.navigate(['/produits']),
        error: (err: any) => this.handleError(err)
      });
    }
  }

  private handleError(err: any): void {
    const message = typeof err.error === 'string' ? err.error : (err.error?.title ?? 'Une erreur est survenue.');
    this.errorMessage.set(message);
    this.isSaving.set(false);
  }
}