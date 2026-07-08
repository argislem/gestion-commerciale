import { Component } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive,CommonModule],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  navItems = [
    { label: 'Clients', path: '/clients', icon: 'users' },
    { label: 'Produits', path: '/produits', icon: 'box' },
    { label: 'Commandes', path: '/commandes', icon: 'file-text' }
  ];
}