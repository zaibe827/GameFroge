import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AuthResponse,
  GameDetails,
  GameQuery,
  GameSummary,
  LoginRequest,
  PagedResult,
  RegisterRequest
} from '../../models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiUrl;

  getGames(query: GameQuery = {}): Observable<PagedResult<GameSummary>> {
    let params = new HttpParams();
    Object.entries(query).forEach(([key, value]) => {
      if (value !== undefined && value !== null && value !== '') {
        params = params.set(key, String(value));
      }
    });
    return this.http.get<PagedResult<GameSummary>>(`${this.baseUrl}/games`, { params });
  }

  getGame(id: number): Observable<GameDetails> {
    return this.http.get<GameDetails>(`${this.baseUrl}/games/${id}`);
  }

  createGame(data: unknown): Observable<GameDetails> {
    return this.http.post<GameDetails>(`${this.baseUrl}/games`, data);
  }

  updateGame(id: number, data: unknown): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/games/${id}`, data);
  }

  deleteGame(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/games/${id}`);
  }

  getGenres(): Observable<{ id: number; name: string }[]> {
    return this.http.get<{ id: number; name: string }[]>(`${this.baseUrl}/genres`);
  }

  login(data: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/auth/login`, data);
  }

  register(data: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/auth/register`, data);
  }
}
