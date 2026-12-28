import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { FaqApiService } from '../../services/faq-api.service';
import { KnowledgeArticle } from '../../models/api.models';

@Component({
  selector: 'app-knowledge-base',
  standalone: true,
  imports: [FormsModule, DatePipe],
  templateUrl: './knowledge-base.component.html'
})
export class KnowledgeBaseComponent implements OnInit {
  readonly auth = inject(AuthService);
  private readonly api = inject(FaqApiService);
  private readonly cdr = inject(ChangeDetectorRef);

  articles: KnowledgeArticle[] = [];
  loading = false;
  search = '';
  error = '';
  message = '';

  showForm = false;
  editingId: number | null = null;
  formTitle = '';
  formContent = '';
  formTags = '';
  saving = false;
  reindexing = false;

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';

    this.api.getArticles(this.search.trim()).subscribe({
      next: (data) => {
        this.articles = data;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error =
          err?.error?.message ?? 'Failed to load knowledge base.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  startCreate(): void {
    this.editingId = null;
    this.formTitle = '';
    this.formContent = '';
    this.formTags = '';
    this.showForm = true;
    this.message = '';
  }

  startEdit(article: KnowledgeArticle): void {
    this.editingId = article.id;
    this.formTitle = article.title;
    this.formContent = article.content;
    this.formTags = article.tags.join(', ');
    this.showForm = true;
    this.message = '';
  }

  save(): void {
    this.saving = true;
    this.error = '';
    this.message = '';

    const tags = this.formTags
      .split(',')
      .map((tag) => tag.trim())
      .filter((tag) => tag.length > 0);

    const payload = {
      title: this.formTitle.trim(),
      content: this.formContent.trim(),
      tags
    };

    const request$ = this.editingId
      ? this.api.updateArticle(this.editingId, payload)
      : this.api.createArticle(payload);

    request$.subscribe({
      next: () => {
        this.saving = false;
        this.showForm = false;
        this.message = this.editingId
          ? 'Article updated.'
          : 'Article created.';
        this.load();
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = err?.error?.message ?? 'Failed to save article.';
        this.saving = false;
        this.cdr.detectChanges();
      }
    });
  }

  delete(article: KnowledgeArticle): void {
    if (!confirm(`Archive article "${article.title}"?`)) return;

    this.api.deleteArticle(article.id).subscribe({
      next: () => {
        this.message = 'Article archived.';
        this.load();
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = err?.error?.message ?? 'Failed to delete article.';
        this.cdr.detectChanges();
      }
    });
  }

  reindex(): void {
    this.reindexing = true;
    this.error = '';
    this.message = '';

    this.api.reindexEmbeddings().subscribe({
      next: (result) => {
        this.reindexing = false;
        this.message =
          `Reindex complete: ${result.updatedCount}/${result.totalArticles} ` +
          `updated (${result.failedCount} failed).`;
        this.load();
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.reindexing = false;
        this.error = err?.error?.message ?? 'Reindex failed.';
        this.cdr.detectChanges();
      }
    });
  }
}