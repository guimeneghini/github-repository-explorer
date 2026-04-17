import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs';
import { RepositorioService } from '../../services/repositorio.service';
import { FavoriteRepositoryRequest, Repository } from '../../models/repository.model';

@Component({
  selector: 'app-repositorios',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './repos.component.html',
  styleUrls: ['./repos.component.css']
})
export class RepositoriosComponent implements OnInit {
  termoBusca = '';
  repositorios: Repository[] = [];
  favoritos: Repository[] = [];
  modoOrdenacao: 'search' | 'relevant' = 'search';
  ultimoModoBuscado: 'search' | 'relevant' = 'search';
  carregandoBusca = false;
  carregandoFavoritos = false;
  mensagemErro = '';
  private buscaRequestId = 0;

  constructor(private readonly repositorioService: RepositorioService) {}

  ngOnInit(): void {
    this.carregarFavoritos();
  }

  buscarRepos(): void {
    const termo = this.termoBusca.trim();
    const modoAtual = this.modoOrdenacao;

    if (!termo) {
      this.repositorios = [];
      this.mensagemErro = '';
      return;
    }

    const requestId = ++this.buscaRequestId;

    this.carregandoBusca = true;
    this.mensagemErro = '';

    const request =
      modoAtual === 'relevant'
        ? this.repositorioService.getRelevantRepositories(termo)
        : this.repositorioService.searchRepositories(termo);

    request
      .pipe(finalize(() => {
        if (requestId === this.buscaRequestId) {
          this.carregandoBusca = false;
        }
      }))
      .subscribe({
        next: (repositories) => {
          if (requestId !== this.buscaRequestId) {
            return;
          }

          this.ultimoModoBuscado = modoAtual;
          this.repositorios = repositories;
        },
        error: () => {
          if (requestId !== this.buscaRequestId) {
            return;
          }

          this.repositorios = [];
          this.mensagemErro = 'Nao foi possivel consultar os repositorios no momento.';
        }
      });
  }

  carregarFavoritos(): void {
    this.carregandoFavoritos = true;

    this.repositorioService
      .getFavorites()
      .pipe(finalize(() => (this.carregandoFavoritos = false)))
      .subscribe({
        next: (favorites) => {
          this.favoritos = favorites;
        },
        error: () => {
          this.favoritos = [];
        }
      });
  }

  alternarFavorito(repository: Repository): void {
    if (repository.isFavorite) {
      this.repositorioService.removeFavorite(repository.id).subscribe({
        next: () => {
          this.atualizarFavorito(repository.id, false);
          this.favoritos = this.favoritos.filter((favorite) => favorite.id !== repository.id);
        },
        error: () => {
          this.mensagemErro = 'Nao foi possivel atualizar os favoritos.';
        }
      });

      return;
    }

    this.repositorioService.addFavorite(this.toFavoriteRequest(repository)).subscribe({
      next: () => {
        this.atualizarFavorito(repository.id, true);
        this.favoritos = [this.marcarComoFavorito(repository), ...this.favoritos];
      },
      error: () => {
        this.mensagemErro = 'Nao foi possivel atualizar os favoritos.';
      }
    });
  }

  definirModoOrdenacao(modo: 'search' | 'relevant'): void {
    if (this.modoOrdenacao === modo) {
      return;
    }

    this.modoOrdenacao = modo;

    if (this.termoBusca.trim()) {
      this.buscarRepos();
    }
  }

  trackByRepositoryId(_: number, repository: Repository): number {
    return repository.id;
  }

  get tituloResultados(): string {
    return this.ultimoModoBuscado === 'relevant'
      ? 'Repositorios por relevancia'
      : 'Repositorios encontrados';
  }

  private atualizarFavorito(repositoryId: number, isFavorite: boolean): void {
    this.repositorios = this.repositorios.map((repository) =>
      repository.id === repositoryId ? { ...repository, isFavorite } : repository
    );
  }

  private marcarComoFavorito(repository: Repository): Repository {
    return { ...repository, isFavorite: true };
  }

  private toFavoriteRequest(repository: Repository): FavoriteRepositoryRequest {
    return {
      id: repository.id,
      name: repository.name,
      fullName: repository.fullName,
      description: repository.description,
      url: repository.url,
      stars: repository.stars,
      forks: repository.forks,
      watchers: repository.watchers
    };
  }
}
