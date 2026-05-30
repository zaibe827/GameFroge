export interface GameSummary {
  id: number;
  name: string;
  genre: string;
  price: number;
  releaseDate: string;
}

export interface GameDetails extends GameSummary {
  genreId: number;
}

export interface CreateGameRequest {
  name: string;
  genreId: number;
  price: number;
  releaseDate: string;
}

export interface UpdateGameRequest extends CreateGameRequest {}

export interface Genre {
  id: number;
  name: string;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface GameQuery {
  page?: number;
  pageSize?: number;
  search?: string;
  genreId?: number;
  minPrice?: number;
  maxPrice?: number;
  sortBy?: string;
  sortOrder?: string;
}

export interface LoginRequest {
  username: string;
  password: string;
}

export interface RegisterRequest {
  username: string;
  email: string;
  password: string;
}

export interface AuthResponse {
  token: string;
  username: string;
  email: string;
  role: string;
  expiresAt: string;
}

export interface UserProfile {
  username: string;
  email: string;
  role: string;
}
