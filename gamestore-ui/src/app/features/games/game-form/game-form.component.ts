import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ApiService } from '../../../core/services/api.service';
import { Genre } from '../../../models';

@Component({
  selector: 'app-game-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './game-form.component.html',
  styleUrl: './game-form.component.scss'
})
export class GameFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly api = inject(ApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  protected readonly isEdit = signal(false);
  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly genres = signal<Genre[]>([]);
  private gameId: number | null = null;

  protected readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(50)]],
    genreId: [0, [Validators.required, Validators.min(1)]],
    price: [0, [Validators.required, Validators.min(0.01), Validators.max(9999)]],
    releaseDate: ['', Validators.required]
  });

  ngOnInit(): void {
    this.api.getGenres().subscribe({
      next: (genres) => this.genres.set(genres),
      error: () => this.error.set('Failed to load genres.')
    });

    const id = this.route.snapshot.paramMap.get('id');
    if (id && id !== 'new') {
      this.isEdit.set(true);
      this.gameId = +id;
      this.loadGame(this.gameId);
    }
  }

  private loadGame(id: number): void {
    this.loading.set(true);
    this.api.getGame(id).subscribe({
      next: (game) => {
        this.form.patchValue({
          name: game.name,
          genreId: game.genreId,
          price: game.price,
          releaseDate: game.releaseDate
        });
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Game not found.');
        this.loading.set(false);
      }
    });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.error.set(null);
    const data = this.form.getRawValue();

    if (this.isEdit() && this.gameId) {
      this.api.updateGame(this.gameId, data).subscribe({
        next: () => this.router.navigate(['/games']),
        error: (err: { error?: { message?: string } }) => {
          this.error.set(err.error?.message ?? 'Failed to save game.');
          this.loading.set(false);
        }
      });
    } else {
      this.api.createGame(data).subscribe({
        next: () => this.router.navigate(['/games']),
        error: (err: { error?: { message?: string } }) => {
          this.error.set(err.error?.message ?? 'Failed to save game.');
          this.loading.set(false);
        }
      });
    }
  }
}
