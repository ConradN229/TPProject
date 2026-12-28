import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { DatePipe, PercentPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { FaqApiService } from '../../services/faq-api.service';
import { QuestionDetail } from '../../models/api.models';

@Component({
  selector: 'app-question-detail',
  standalone: true,
  imports: [FormsModule, RouterLink, DatePipe, PercentPipe],
  templateUrl: './question-detail.component.html'
})
export class QuestionDetailComponent implements OnInit {
  readonly auth = inject(AuthService);
  private readonly api = inject(FaqApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly cdr = inject(ChangeDetectorRef);

  q: QuestionDetail | null = null;
  loading = true;
  error = '';
  busy = false;
  actionError = '';
  actionSuccess = '';

  mode: 'none' | 'edit' | 'reject' = 'none';
  editedAnswer = '';
  adminNote = '';
  rejectReason = '';

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.load(id);
  }

  canReview(): boolean {
    return !!this.q &&
      this.q.status !== 'Approved' &&
      this.q.status !== 'Rejected';
  }

  load(id: number): void {
    this.loading = true;
    this.error = '';

    this.api.getQuestionById(id).subscribe({
      next: (data) => {
        this.q = data;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.error = err?.status === 403
          ? 'You do not have permission to view this question.'
          : err?.error?.message ?? 'Question not found.';

        this.loading = false;
        this.cdr.detectChanges();
      }
    });
  }

  openEdit(): void {
    this.mode = 'edit';
    this.editedAnswer = this.q?.latestSuggestion?.suggestedAnswer ?? '';
    this.adminNote = '';
  }

  openReject(): void {
    this.mode = 'reject';
    this.rejectReason = '';
  }

  approve(): void {
    if (!this.q) return;

    this.runAction(
      this.api.approveQuestion(this.q.id),
      'Answer approved.'
    );
  }

  editApprove(): void {
    if (!this.q) return;

    this.runAction(
      this.api.editApproveQuestion(
        this.q.id,
        this.editedAnswer.trim(),
        this.adminNote.trim()
      ),
      'Edited answer approved.'
    );
  }

  reject(): void {
    if (!this.q) return;

    this.runAction(
      this.api.rejectQuestion(this.q.id, this.rejectReason.trim()),
      'Question rejected.'
    );
  }

  regenerate(): void {
    if (!this.q) return;

    this.runAction(
      this.api.regenerateSuggestion(this.q.id),
      'AI suggestion regenerated.'
    );
  }

  private runAction(
    obs$: ReturnType<FaqApiService['approveQuestion']>,
    successMsg: string
  ): void {
    this.busy = true;
    this.actionError = '';
    this.actionSuccess = '';

    obs$.subscribe({
      next: (updated) => {
        this.q = updated;
        this.busy = false;
        this.mode = 'none';
        this.actionSuccess = successMsg;
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.actionError = err?.error?.message ?? 'Action failed.';
        this.busy = false;
        this.cdr.detectChanges();
      }
    });
  }
}