import { Routes } from '@angular/router';
import { authGuard } from './core/auth.guard';
import { LoginComponent } from './pages/login/login.component';
import { QuestionsComponent } from './pages/question/questions.component';
import { QuestionDetailComponent } from './pages/question-detail/question-detail.component';
import { KnowledgeBaseComponent } from './pages/knowledge-base/knowledge-base.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'questions', component: QuestionsComponent, canActivate: [authGuard] },
  { path: 'questions/:id', component: QuestionDetailComponent, canActivate: [authGuard] },
  { path: 'kb', component: KnowledgeBaseComponent, canActivate: [authGuard] },
  { path: '', redirectTo: 'questions', pathMatch: 'full' },
  { path: '**', redirectTo: 'questions' }
];