import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { DatePipe, PercentPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { FaqApiService } from '../../services/faq-api.service';
import { QuestionSummary } from '../../models/api.models';

@Component({
  selector: 'app-questions',
  standalone: true,
  imports: [FormsModule, RouterLink, DatePipe, PercentPipe],
  templateUrl: './questions.component.html'
})
export class QuestionsComponent implements OnInit {
  readonly auth = inject(AuthService);
  private readonly api = inject(FaqApiService);
  private readonly router = inject(Router);
  private readonly cdr = inject(ChangeDetectorRef);

  questions: QuestionSummary[] = [];
  loading = false;
  error = '';
  search = '';
  statusFilter = '';

  showForm = false;
  newTitle = '';
  newBody = '';
  submitting = false;
  submitError = '';

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';

    this.api.getQuestions(this.statusFilter, this.search.trim()).subscribe({
      next: (data) => {
        this.questions = data;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = err?.error?.message ?? 'Failed to load questions.';
        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  submitQuestion(): void {
    this.submitError = '';
    this.submitting = true;

    this.api.submitQuestion(
      this.newTitle.trim(),
      this.newBody.trim()
    ).subscribe({
      next: (created) => {
        this.submitting = false;
        this.router.navigate(['/questions', created.id]);
      },
      error: (err) => {
        this.submitError =
          err?.error?.message ?? 'Failed to submit question.';
        this.submitting = false;
      }
    });
  }
}