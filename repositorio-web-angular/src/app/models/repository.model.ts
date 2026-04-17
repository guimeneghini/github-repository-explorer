export interface Repository {
  id: number;
  name: string;
  fullName: string;
  description: string;
  url: string;
  stars: number;
  forks: number;
  watchers: number;
  isFavorite: boolean;
  relevanceScore: number | null;
}

export interface FavoriteRepositoryRequest {
  id: number;
  name: string;
  fullName: string;
  description: string;
  url: string;
  stars: number;
  forks: number;
  watchers: number;
}
