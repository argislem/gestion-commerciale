import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Commande, CommandeInput } from './commande.model';

@Injectable({
  providedIn: 'root'
})
export class CommandeService {
  private apiUrl = `${environment.apiUrl}/orders`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Commande[]> {
    return this.http.get<Commande[]>(this.apiUrl);
  }

  getById(id: number): Observable<Commande> {
    return this.http.get<Commande>(`${this.apiUrl}/${id}`);
  }

  create(commande: CommandeInput): Observable<Commande> {
    return this.http.post<Commande>(this.apiUrl, commande);
  }

  update(id: number, commande: CommandeInput): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, commande);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  validate(id: number): Observable<Commande> {
    return this.http.post<Commande>(`${this.apiUrl}/${id}/validate`, {});
  }
}