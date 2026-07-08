import { Routes } from '@angular/router';
import { ClientList } from './features/clients/client-list/client-list';
import { ClientForm } from './features/clients/client-form/client-form';
import { ClientDetail } from './features/clients/client-detail/client-detail';
import { ProduitList } from './features/produits/produit-list/produit-list';
import { ProduitForm } from './features/produits/produit-form/produit-form';
import { ProduitDetail } from './features/produits/produit-detail/produit-detail';
import { CommandeList } from './features/commandes/commande-list/commande-list';
import { CommandeForm } from './features/commandes/commande-form/commande-form';
import { CommandeDetail } from './features/commandes/commande-detail/commande-detail';

export const routes: Routes = [
  { path: '', redirectTo: 'clients', pathMatch: 'full' },

  { path: 'clients', component: ClientList },
  { path: 'clients/nouveau', component: ClientForm },
  { path: 'clients/:id/modifier', component: ClientForm },
  { path: 'clients/:id', component: ClientDetail },

  { path: 'produits', component: ProduitList },
  { path: 'produits/nouveau', component: ProduitForm },
  { path: 'produits/:id/modifier', component: ProduitForm },
  { path: 'produits/:id', component: ProduitDetail },

  { path: 'commandes', component: CommandeList },
  { path: 'commandes/nouveau', component: CommandeForm },
  { path: 'commandes/:id/modifier', component: CommandeForm },
  { path: 'commandes/:id', component: CommandeDetail }
];