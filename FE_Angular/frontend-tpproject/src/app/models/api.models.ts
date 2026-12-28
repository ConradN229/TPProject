export type UserRole = 'User' | 'Admin';

export type QuestionStatus =
  | 'Pending'
  | 'Suggested'
  | 'Approved'
  | 'Rejected'
  | 'NeedsManualReview';

export interface UserProfile {
  id: number;
  email: string;
  fullName: string;
  role: UserRole;
}

export interface AuthResponse {
  accessToken: string;
  expiresAt: string;
  user: UserProfile;
}

export interface KnowledgeArticle {
  id: number;
  title: string;
  content: string;
  tags: string[];
  hasEmbedding: boolean;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface KnowledgeArticleRequest {
  title: string;
  content: string;
  tags: string[];
}

export interface ReindexResult {
  totalArticles: number;
  updatedCount: number;
  failedCount: number;
}

export interface SourceArticleRef {
  id: number;
  title: string;
  isActive: boolean;
}

export interface AiSuggestion {
  id: number;
  suggestedAnswer: string;
  confidence: number;
  sources: SourceArticleRef[];
  reasoning: string | null;
  modelUsed: string;
  decision: string;
  createdAt: string;
}

export interface QuestionSummary {
  id: number;
  title: string;
  status: QuestionStatus;
  askedByName: string;
  latestConfidence: number | null;
  createdAt: string;
  reviewedAt: string | null;
}

export interface QuestionDetail {
  id: number;
  title: string;
  body: string;
  status: QuestionStatus;
  finalAnswer: string | null;
  adminNote: string | null;
  askedById: number;
  askedByName: string;
  reviewedByName: string | null;
  createdAt: string;
  reviewedAt: string | null;
  latestSuggestion: AiSuggestion | null;
  suggestionHistory: AiSuggestion[];
}