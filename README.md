# EdTech Platform

Полноценный стартовый проект платформы онлайн-обучения с демонстрацией пяти паттернов проектирования.

---

## Стек технологий

| Слой | Технологии |
|---|---|
| Backend | ASP.NET 8 Web API, Entity Framework Core (In-Memory), JWT, Swagger |
| Frontend | Next.js 14 (App Router), TypeScript, Tailwind CSS |

---

## Структура монорепо

```
EdTechPlatform/
├── EdTechPlatform.sln
├── README.md
│
├── backend/
│   └── EdTechPlatform.Api/
│       ├── Controllers/          → REST-контроллеры (Auth, Courses, Lessons, Tests, Enrollments, Progress, Notifications, Patterns)
│       ├── Domain/
│       │   ├── Entities/         → Доменные модели (User, Course, Lesson, Test, Enrollment, Progress, Notification)
│       │   └── DTOs/             → Входные/выходные DTO
│       ├── Infrastructure/       → AppDbContext (EF Core In-Memory)
│       ├── Patterns/
│       │   ├── Singleton/        → UserSessionManager
│       │   ├── Decorator/        → ICourseContent, BaseCourse, декораторы
│       │   └── Builder/          → ICoursePlanBuilder, строители, CoursePlanDirector
│       ├── Services/             → AuthService, CourseService, LessonService, …
│       └── Program.cs
│
└── frontend/
    ├── app/
    │   ├── page.tsx              → Главная страница
    │   ├── courses/page.tsx      → Каталог курсов
    │   ├── courses/[id]/page.tsx → Детальная страница курса + выбор тарифа (Decorator)
    │   ├── lessons/[id]/page.tsx → Просмотр урока
    │   ├── admin/page.tsx        → Админка
    │   ├── components/
    │   │   ├── layout/Navbar.tsx → Навбар + Сайдбар через Abstract Factory
    │   │   ├── CourseCard.tsx    → Карточка курса через Abstract Factory + Factory
    │   │   └── ui/buttons/       → ButtonFactory (Factory pattern)
    │   └── globals.css
    ├── lib/
    │   ├── api.ts                → API-клиент (все HTTP-вызовы к backend)
    │   └── theme/
    │       ├── IThemeFactory.ts  → Интерфейс Abstract Factory
    │       ├── LightThemeFactory.tsx → Светлая тема
    │       ├── DarkThemeFactory.tsx  → Тёмная тема
    │       └── ThemeContext.tsx  → Провайдер / переключатель темы
    └── package.json
```

---

## Паттерны проектирования

### Backend

#### 1. Singleton — `UserSessionManager`
**Файл:** `backend/EdTechPlatform.Api/Patterns/Singleton/UserSessionManager.cs`

Хранит карту активных сессий (`UserId → UserSession`) в `ConcurrentDictionary`.  
Методы: `CreateSession`, `GetCurrentSession`, `UpdateCurrentCourse`, `UpdateCurrentLesson`, `Logout`.

Регистрация в DI:
```csharp
builder.Services.AddSingleton<UserSessionManager>();
// Единственный экземпляр на всё время жизни приложения
```

**Демо-endpoint:** `GET /api/patterns/session`, `PUT /api/patterns/session/course/{courseId}`

**Риски:** В распределённой системе данные рассинхронизируются между инстансами.  
Решение: заменить на Redis Distributed Cache.

---

#### 2. Decorator — Расширение курсов
**Файл:** `backend/EdTechPlatform.Api/Patterns/Decorator/`

```
ICourseContent (интерфейс)
└── BaseCourse (базовый курс)
    ├── CertificateCourseDecorator (+сертификат, +500₽)
    └── ExtraMaterialsCourseDecorator (+PDF/чеклисты, +300₽)
```

Декораторы стекуются:
```csharp
ICourseContent content = new BaseCourse(title, description, 1000m);
content = new CertificateCourseDecorator(content);
content = new ExtraMaterialsCourseDecorator(content); // enterprise
```

**Демо-endpoint:** `GET /api/courses/{id}/decorated?tier=premium`

Тариф `basic` → без дополнений  
Тариф `premium` → + сертификат  
Тариф `enterprise` → + сертификат + материалы

---

#### 3. Builder + Director — Учебный план
**Файл:** `backend/EdTechPlatform.Api/Patterns/Builder/CoursePlanBuilder.cs`

```
ICoursePlanBuilder (интерфейс)
├── BeginnerCoursePlanBuilder  → простые уроки, лёгкие тесты
└── IntensiveCoursePlanBuilder → много уроков, сложные тесты, лимит времени

CoursePlanDirector
├── BuildBasicCoursePlan(name)     → использует BeginnerCoursePlanBuilder
├── BuildIntensiveCoursePlan(name) → использует IntensiveCoursePlanBuilder
└── BuildFinalExamPlan(name)       → использует IntensiveCoursePlanBuilder
```

**Демо-endpoint:** `POST /api/patterns/course-plan`
```json
{ "planType": "intensive", "courseName": "C# Course" }
```

---

### Frontend

#### 4. Factory — ButtonFactory
**Файл:** `frontend/app/components/ui/buttons/ButtonFactory.tsx`

```typescript
// Реестр — добавить новый тип = добавить одну строку
const buttonRegistry: Record<ButtonType, React.FC<ButtonProps>> = {
  primary:   (...) => <button className="...bg-blue-600..." />,
  secondary: (...) => <button className="...bg-gray-100..." />,
  danger:    (...) => <button className="...bg-red-500..." />,
  outline:   (...) => <button className="border border-blue-600..." />,
  icon:      (...) => <button ...><span>{icon}</span>...</button>,
  ghost:     (...) => <button className="hover:bg-gray-100..." />,
};

// Использование
const EnrollButton = createButton('primary');
const DeleteButton = createButton('danger');
```

Кнопки используются: на главной (Начать), на /courses (Записаться), на /courses/[id] (Начать урок), в /admin (Создать, Сохранить, Удалить).

---

#### 5. Abstract Factory — Тематизация
**Файл:** `frontend/lib/theme/`

```typescript
interface IThemeFactory {
  getPalette(): Palette;
  createButton(props): ReactElement;
  createCard(props): ReactElement;
  createNavbar(props): ReactElement;
  createSidebar(props): ReactElement;
}

class LightThemeFactory implements IThemeFactory { /* светлая палитра */ }
class DarkThemeFactory  implements IThemeFactory { /* тёмная палитра  */ }
```

`ThemeProvider` хранит текущую фабрику. Переключение темы = смена фабрики.  
Выбранная тема сохраняется в `localStorage`.

Компоненты не знают про Light/Dark — они работают только с `IThemeFactory`:
```tsx
const { factory, toggleTheme } = useTheme();
return factory.createCard({ children: ... });
```

---

## Запуск

### Требования
- .NET 8 SDK
- Node.js 18+ и npm (или pnpm/yarn)

### Backend

```bash
cd backend/EdTechPlatform.Api
dotnet restore
dotnet run
# Swagger UI: http://localhost:5000
```

### Frontend

```bash
cd frontend
npm install
npm run dev
# Открыть: http://localhost:3000
```

---

## API Reference (основные эндпоинты)

| Метод | URL | Описание |
|---|---|---|
| POST | `/api/auth/register` | Регистрация |
| POST | `/api/auth/login` | Логин → JWT |
| GET | `/api/courses` | Список курсов |
| GET | `/api/courses/{id}` | Детали курса |
| GET | `/api/courses/{id}/decorated?tier=premium` | **Decorator** демо |
| POST | `/api/courses` | Создать курс (Teacher/Admin) |
| POST | `/api/enrollments` | Записаться на курс |
| GET | `/api/progress/{courseId}` | Прогресс по курсу |
| PUT | `/api/progress/{courseId}` | Обновить прогресс |
| POST | `/api/tests/submit` | Отправить ответы на тест |
| GET | `/api/notifications` | Уведомления |
| GET | `/api/patterns/session` | **Singleton** — текущая сессия |
| POST | `/api/patterns/course-plan` | **Builder+Director** — учебный план |

---

## Тестовые данные (seed)

| Email | Пароль | Роль |
|---|---|---|
| `john@edtech.com` | `Teacher123!` | Teacher |
| `alice@edtech.com` | `Student123!` | Student |

---

## Переменные окружения (Frontend)

Создайте `frontend/.env.local`:
```env
NEXT_PUBLIC_API_URL=http://localhost:5000/api
```
