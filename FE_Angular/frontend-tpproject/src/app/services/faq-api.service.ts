import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  KnowledgeArticle,
  KnowledgeArticleRequest,
  QuestionDetail,
  QuestionSummary,
  ReindexResult
} from '../models/api.models';

@Injectable({ providedIn: 'root' })
export class FaqApiService {
  private readonly http = inject(HttpClient);
  private readonly api = environment.apiBaseUrl;

  // --- Questions & Admin Review ---
  getQuestions(status?: string, search?: string): Observable<QuestionSummary[]> {
    let params = new HttpParams();
    if (status) params = params.set('status', status);
    if (search) params = params.set('search', search);
    return this.http.get<QuestionSummary[]>(`${this.api}/questions`, { params });
  }

  getQuestionById(id: number): Observable<QuestionDetail> {
    return this.http.get<QuestionDetail>(`${this.api}/questions/${id}`);
  }

  submitQuestion(title: string, body: string): Observable<QuestionDetail> {
    return this.http.post<QuestionDetail>(`${this.api}/questions`, { title, body });
  }

  approveQuestion(id: number): Observable<QuestionDetail> {
    return this.http.post<QuestionDetail>(`${this.api}/questions/${id}/approve`, {});
  }

  editApproveQuestion(id: number, finalAnswer: string, adminNote?: string): Observable<QuestionDetail> {
    return this.http.post<QuestionDetail>(`${this.api}/questions/${id}/edit-approve`, {
      finalAnswer,
      adminNote: adminNote || null
    });
  }

  rejectQuestion(id: number, reason: string): Observable<QuestionDetail> {
    return this.http.post<QuestionDetail>(`${this.api}/questions/${id}/reject`, { reason });
  }

  regenerateSuggestion(id: number): Observable<QuestionDetail> {
    return this.http.post<QuestionDetail>(`${this.api}/questions/${id}/regenerate`, {});
  }

  // --- Knowledge Base ---
  getArticles(search?: string): Observable<KnowledgeArticle[]> {
    let params = new HttpParams();
    if (search) params = params.set('search', search);
    return this.http.get<KnowledgeArticle[]>(`${this.api}/kb`, { params });
  }

  createArticle(payload: KnowledgeArticleRequest): Observable<KnowledgeArticle> {
    return this.http.post<KnowledgeArticle>(`${this.api}/kb`, payload);
  }

  updateArticle(id: number, payload: KnowledgeArticleRequest): Observable<KnowledgeArticle> {
    return this.http.put<KnowledgeArticle>(`${this.api}/kb/${id}`, payload);
  }

  deleteArticle(id: number): Observable<void> {
    return this.http.delete<void>(`${this.api}/kb/${id}`);
  }

  reindexEmbeddings(): Observable<ReindexResult> {
    return this.http.post<ReindexResult>(`${this.api}/kb/reindex`, {});
  }
}