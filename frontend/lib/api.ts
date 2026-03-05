/**
 * API client layer — centralises all HTTP calls to the backend.
 * All pages/components import from this file, never fetch() directly.
 */

const API_BASE = process.env.NEXT_PUBLIC_API_URL ?? 'http://localhost:5000/api';

// ── Utility ──────────────────────────────────────────────────────────────────

function getToken(): string | null {
  if (typeof window === 'undefined') return null;
  return localStorage.getItem('edtech_token');
}

async function apiFetch<T>(path: string, init?: RequestInit): Promise<T> {
  const token = getToken();
  const res = await fetch(`${API_BASE}${path}`, {
    ...init,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...init?.headers,
    },
  });
  if (!res.ok) {
    const err = await res.json().catch(() => ({ error: res.statusText }));
    throw new Error(err.error ?? `HTTP ${res.status}`);
  }
  return res.json() as Promise<T>;
}

// ── Types ─────────────────────────────────────────────────────────────────────

export interface AuthResponse { token: string; username: string; role: string; userId: string; }
export interface CourseDto {
  id: string; title: string; description: string; teacherUsername: string;
  tags: string[]; isPublished: boolean; lessonCount: number; createdAt: string;
}
export interface CourseDetailDto extends CourseDto {
  lessons: LessonDto[];
}
export interface LessonDto {
  id: string; title: string; content: string; videoUrl?: string;
  homeworkDescription?: string; orderIndex: number; testCount: number;
}
export interface DecoratedCourseDto {
  id: string; title: string; description: string; hasCertificate: boolean;
  price: number; features: string[]; tier: string;
}
export interface ProgressDto {
  lessonId: string; lessonTitle: string; isCompleted: boolean;
  testScore?: number; lastAccessedAt: string;
}
export interface NotificationDto {
  id: string; type: string; title: string; message: string;
  isRead: boolean; createdAt: string;
}
export interface CoursePlan {
  planName: string; planType: string; description: string;
  passingScore: number; maxAttempts: number; timeLimit?: string;
  sections: { title: string; lessonTitles: string[] }[];
  lessons: { title: string; difficulty: string; durationMinutes: number }[];
  tests: { title: string; difficulty: string; questionCount: number }[];
}

// ── Auth API ──────────────────────────────────────────────────────────────────

export const authApi = {
  register: (data: { username: string; email: string; password: string; role?: string }) =>
    apiFetch<AuthResponse>('/auth/register', { method: 'POST', body: JSON.stringify(data) }),

  login: (data: { email: string; password: string }) =>
    apiFetch<AuthResponse>('/auth/login', { method: 'POST', body: JSON.stringify(data) }),
};

// ── Courses API ───────────────────────────────────────────────────────────────

export const coursesApi = {
  getAll: () => apiFetch<CourseDto[]>('/courses'),
  getById: (id: string) => apiFetch<CourseDetailDto>(`/courses/${id}`),
  getDecorated: (id: string, tier: string) =>
    apiFetch<DecoratedCourseDto>(`/courses/${id}/decorated?tier=${tier}`),
  create: (data: { title: string; description: string; tags: string[] }) =>
    apiFetch<CourseDto>('/courses', { method: 'POST', body: JSON.stringify(data) }),
  update: (id: string, data: Partial<{ title: string; description: string; isPublished: boolean }>) =>
    apiFetch<CourseDto>(`/courses/${id}`, { method: 'PUT', body: JSON.stringify(data) }),
  delete: (id: string) => apiFetch<void>(`/courses/${id}`, { method: 'DELETE' }),
};

// ── Lessons API ───────────────────────────────────────────────────────────────

export const lessonsApi = {
  getByCourse: (courseId: string) => apiFetch<LessonDto[]>(`/courses/${courseId}/lessons`),
  getById: (courseId: string, lessonId: string) =>
    apiFetch<LessonDto>(`/courses/${courseId}/lessons/${lessonId}`),
  create: (courseId: string, data: Omit<LessonDto, 'id' | 'testCount'>) =>
    apiFetch<LessonDto>(`/courses/${courseId}/lessons`, { method: 'POST', body: JSON.stringify(data) }),
  delete: (courseId: string, lessonId: string) =>
    apiFetch<void>(`/courses/${courseId}/lessons/${lessonId}`, { method: 'DELETE' }),
};

// ── Enrollments API ───────────────────────────────────────────────────────────

export const enrollmentsApi = {
  enroll: (courseId: string, pricingTier = 'basic') =>
    apiFetch<unknown>('/enrollments', { method: 'POST', body: JSON.stringify({ courseId, pricingTier }) }),
  getMy: () => apiFetch<unknown[]>('/enrollments/my'),
};

// ── Progress API ──────────────────────────────────────────────────────────────

export const progressApi = {
  getCourse: (courseId: string) => apiFetch<ProgressDto[]>(`/progress/${courseId}`),
  update: (courseId: string, data: { lessonId: string; isCompleted: boolean }) =>
    apiFetch<ProgressDto>(`/progress/${courseId}`, { method: 'PUT', body: JSON.stringify(data) }),
};

// ── Notifications API ─────────────────────────────────────────────────────────

export const notificationsApi = {
  getAll: () => apiFetch<NotificationDto[]>('/notifications'),
  markRead: (id: string) => apiFetch<void>(`/notifications/${id}/read`, { method: 'PUT' }),
};

// ── Patterns API (демо) ───────────────────────────────────────────────────────

export const patternsApi = {
  buildCoursePlan: (planType: string, courseName: string) =>
    apiFetch<CoursePlan>('/patterns/course-plan', {
      method: 'POST',
      body: JSON.stringify({ planType, courseName }),
    }),
};
