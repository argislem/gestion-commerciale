import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ClientService } from '../client';
import { Client } from '../client.model';

@Component({
  selector: 'app-client-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './client-list.html',
  styleUrl: './client-list.scss'
})
export class ClientList implements OnInit {
  clients = signal<Client[]>([]);
  isLoading = signal(true);
  errorMessage = signal('');

  constructor(private clientService: ClientService) {}

  ngOnInit(): void {
    this.loadClients();
  }

  loadClients(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.clientService.getAll().subscribe({
      next: (data) => {
        this.clients.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.errorMessage.set('Impossible de charger les clients. Vérifiez que l\'API est démarrée.');
        this.isLoading.set(false);
      }
    });
  }

  deleteClient(id: number): void {
    if (!confirm('Supprimer ce client ?')) return;

    this.clientService.delete(id).subscribe({
      next: () => {
        this.clients.set(this.clients().filter(c => c.id !== id));
      },
      error: () => {
        alert('Impossible de supprimer ce client (il possède peut-être des commandes).');
      }
    });
  }
}