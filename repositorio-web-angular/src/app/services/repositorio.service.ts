import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { FavoriteRepositoryRequest, Repository } from '../models/repository.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class RepositorioService {
  private readonly apiBaseUrl = environment.apiBaseUrl;

  constructor(private readonly http: HttpClient) {}

  searchRepositories(name: string): Observable<Repository[]> {
    return this.http.get<Repository[]>(`${this.apiBaseUrl}/repositories/search`, {
      params: { name }
    });
  }

  getRelevantRepositories(name: string): Observable<Repository[]> {
    return this.http.get<Repository[]>(`${this.apiBaseUrl}/repositories/relevant`, {
      params: { name }
    });
  }

  getFavorites(): Observable<Repository[]> {
    return this.http.get<Repository[]>(`${this.apiBaseUrl}/favorites`);
  }

  addFavorite(repository: FavoriteRepositoryRequest): Observable<void> {
    return this.http.post<void>(`${this.apiBaseUrl}/favorites`, repository);
  }

  removeFavorite(repositoryId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiBaseUrl}/favorites/${repositoryId}`);
  }
}
