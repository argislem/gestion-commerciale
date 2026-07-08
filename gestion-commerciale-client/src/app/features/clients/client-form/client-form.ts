import { Component, OnInit, signal, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { ClientService } from '../client';

@Component({
  selector: 'app-client-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './client-form.html',
  styleUrl: './client-form.scss'
})
export class ClientForm implements OnInit {
  private fb = inject(FormBuilder);
  private clientService = inject(ClientService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  clientId: number | null = null;
  isEditMode = signal(false);
  isSaving = signal(false);
  errorMessage = signal('');

  form = this.fb.nonNullable.group({
    nom: ['', [Validators.required, Validators.maxLength(100)]],
    prenom: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email]],
    telephone: ['', [Validators.required, Validators.maxLength(20)]],
    adresse: ['', [Validators.maxLength(200)]]
  });

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.clientId = +idParam;
      this.isEditMode.set(true);
      this.clientService.getById(this.clientId).subscribe({
        next: (client) => this.form.patchValue(client),
        error: () => this.errorMessage.set('Client introuvable.')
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

    if (this.isEditMode() && this.clientId) {
      this.clientService.update(this.clientId, value).subscribe({
        next: () => this.router.navigate(['/clients']),
        error: (err: any) => {
          this.errorMessage.set(err.error?.title ?? 'Une erreur est survenue lors de l\'enregistrement.');
          this.isSaving.set(false);
        }
      });
    } else {
      this.clientService.create(value).subscribe({
        next: () => this.router.navigate(['/clients']),
        error: (err: any) => {
          this.errorMessage.set(err.error?.title ?? 'Une erreur est survenue lors de l\'enregistrement.');
          this.isSaving.set(false);
        }
      });
    }
  }
}