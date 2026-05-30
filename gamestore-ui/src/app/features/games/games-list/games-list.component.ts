import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiService } from '../../../core/services/api.service';
import { AuthService } from '../../../core/services/auth.service';
import { GameQuery, GameSummary, Genre } from '../../../models';

interface PaginationInfo {
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

@Component({
  selector: 'app-games-list',
  imports: [FormsModule, RouterLink],
  templateUrl: './games-list.component.html',
  styleUrl: './games-list.component.scss'
})
export class GamesListComponent implements OnInit {
  private readonly api = inject(ApiService);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly isAdmin = this.auth.isAdmin;
  protected readonly loading = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly games = signal<GameSummary[]>([]);
  protected readonly genres = signal<Genre[]>([]);
  protected readonly pagination = signal<PaginationInfo | null>(null);

  protected search = '';
  protected genreId: number | null = null;
  protected minPrice: number | null = null;
  protected maxPrice: number | null = null;
  protected sortBy = 'name';
  protected sortOrder = 'asc';
  protected page = 1;
  protected readonly pageSize = 12;

  ngOnInit(): void {
    this.api.getGenres().subscribe({
      next: (genres) => this.genres.set(genres),
      error: () => this.genres.set([])
    });
    this.loadGames();
  }

  loadGames(): void {
    this.loading.set(true);
    this.error.set(null);

    const query: GameQuery = {
      page: this.page,
      pageSize: this.pageSize,
      sortBy: this.sortBy,
      sortOrder: this.sortOrder
    };

    if (this.search.trim()) query.search = this.search.trim();
    if (this.genreId) query.genreId = this.genreId;
    if (this.minPrice != null) query.minPrice = this.minPrice;
    if (this.maxPrice != null) query.maxPrice = this.maxPrice;

    this.api.getGames(query).subscribe({
      next: (result) => {
        this.games.set(result.items);
        this.pagination.set({
          page: result.page,
          pageSize: result.pageSize,
          totalCount: result.totalCount,
          totalPages: result.totalPages,
          hasPreviousPage: result.hasPreviousPage,
          hasNextPage: result.hasNextPage
        });
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Failed to load games. Make sure the API is running.');
        this.loading.set(false);
      }
    });
  }

  applyFilters(): void {
    this.page = 1;
    this.loadGames();
  }

  clearFilters(): void {
    this.search = '';
    this.genreId = null;
    this.minPrice = null;
    this.maxPrice = null;
    this.sortBy = 'name';
    this.sortOrder = 'asc';
    this.page = 1;
    this.loadGames();
  }

  goToPage(page: number): void {
    this.page = page;
    this.loadGames();
  }

  deleteGame(id: number, name: string): void {
    if (!confirm(`Delete "${name}"?`)) return;

    this.api.deleteGame(id).subscribe({
      next: () => this.loadGames(),
      error: () => alert('Failed to delete game.')
    });
  }

  formatPrice(price: number): string {
    return `$${price.toFixed(2)}`;
  }

  formatDate(date: string): string {
    return new Date(date).toLocaleDateString(undefined, {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    });
  }
}
