'use client';
import { useEffect, useState } from 'react';
import { useParams } from 'next/navigation';
import { useTheme } from '@/lib/theme';
import { Navbar } from '../../components/layout/Navbar';
import { coursesApi, enrollmentsApi, progressApi, type CourseDetailDto, type ProgressDto, type DecoratedCourseDto } from '@/lib/api';
import { createButton } from '../../components/ui/buttons/ButtonFactory';

// FACTORY: разные типы кнопок для страницы курса
const EnrollButton = createButton('primary');      // Записаться на курс
const StartButton = createButton('secondary');     // Начать урок / Продолжить
const TestButton = createButton('outline');        // Пройти тест
const TierButton = createButton('ghost');          // Выбор тарифа

const TIERS = ['basic', 'premium', 'enterprise'] as const;
type Tier = typeof TIERS[number];

export default function CoursePage() {
  const { id } = useParams<{ id: string }>();
  const { factory } = useTheme();
  const palette = factory.getPalette();

  const [course, setCourse] = useState<CourseDetailDto | null>(null);
  const [decorated, setDecorated] = useState<DecoratedCourseDto | null>(null);
  const [progress, setProgress] = useState<ProgressDto[]>([]);
  const [tier, setTier] = useState<Tier>('basic');
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!id) return;
    Promise.all([
      coursesApi.getById(id),
      coursesApi.getDecorated(id, tier),
      progressApi.getCourse(id).catch(() => []),
    ]).then(([c, d, p]) => {
      setCourse(c); setDecorated(d); setProgress(p);
    }).finally(() => setLoading(false));
  }, [id, tier]);

  const handleEnroll = async () => {
    try {
      await enrollmentsApi.enroll(id, tier);
      alert('Вы записаны!');
    } catch (e: any) { alert(e.message); }
  };

  const handleCompleteLesson = async (lessonId: string) => {
    await progressApi.update(id, { lessonId, isCompleted: true });
    setProgress(prev => prev.map(p => p.lessonId === lessonId ? { ...p, isCompleted: true } : p));
  };

  if (loading) return <div className={`min-h-screen ${palette.bg} flex items-center justify-center`}><p className={palette.textMuted}>Загрузка...</p></div>;
  if (!course) return <div className={`min-h-screen ${palette.bg}`}><Navbar /><p className={`p-8 ${palette.textMuted}`}>Курс не найден.</p></div>;

  const completedCount = progress.filter(p => p.isCompleted).length;
  const totalCount = course.lessons.length;
  const progressPct = totalCount > 0 ? Math.round((completedCount / totalCount) * 100) : 0;

  return (
    <div className={`min-h-screen ${palette.bg}`}>
      <Navbar currentPath="/courses" />
      <main className="max-w-5xl mx-auto px-6 py-10">

        {/* Заголовок */}
        <div className="mb-6">
          <h1 className={`text-3xl font-bold mb-2 ${palette.text}`}>{course.title}</h1>
          <p className={`mb-3 ${palette.textMuted}`}>{course.description}</p>
          <div className="flex items-center gap-3 flex-wrap">
            <span className={`text-sm ${palette.textMuted}`}>👨‍🏫 {course.teacherUsername}</span>
            {course.tags.map(t => (
              <span key={t} className="text-xs px-2 py-0.5 rounded-full bg-blue-100 text-blue-700 dark:bg-indigo-900 dark:text-indigo-300">{t}</span>
            ))}
          </div>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          {/* Левая часть — уроки */}
          <div className="lg:col-span-2">
            {/* Прогресс-бар */}
            {progress.length > 0 && (
              <div className="mb-6">
                <div className="flex justify-between text-sm mb-1">
                  <span className={palette.text}>Прогресс</span>
                  <span className={palette.textMuted}>{completedCount}/{totalCount} уроков ({progressPct}%)</span>
                </div>
                <div className={`h-2 rounded-full ${palette.border} bg-gray-200 dark:bg-slate-700`}>
                  <div className="h-2 rounded-full bg-blue-500 dark:bg-indigo-500 transition-all" style={{ width: `${progressPct}%` }} />
                </div>
              </div>
            )}

            <h2 className={`text-xl font-semibold mb-4 ${palette.text}`}>Уроки ({totalCount})</h2>
            <div className="flex flex-col gap-3">
              {course.lessons.sort((a, b) => a.orderIndex - b.orderIndex).map(lesson => {
                const prog = progress.find(p => p.lessonId === lesson.id);
                return factory.createCard({
                  key: lesson.id,
                  className: 'p-4',
                  children: (
                    <div className="flex items-center justify-between gap-4">
                      <div className="flex items-center gap-3">
                        <span className={`text-lg ${prog?.isCompleted ? 'opacity-100' : 'opacity-30'}`}>✅</span>
                        <div>
                          <p className={`font-medium ${palette.text}`}>{lesson.orderIndex + 1}. {lesson.title}</p>
                          <p className={`text-xs ${palette.textMuted}`}>{lesson.testCount} тест(ов)</p>
                        </div>
                      </div>
                      <div className="flex gap-2">
                        {/* FACTORY: кнопки созданы через createButton */}
                        <StartButton onClick={() => window.location.href = `/lessons/${lesson.id}`}>
                          {prog?.isCompleted ? 'Повторить' : 'Начать'}
                        </StartButton>
                        {!prog?.isCompleted && (
                          <TestButton onClick={() => handleCompleteLesson(lesson.id)}>
                            Завершить
                          </TestButton>
                        )}
                      </div>
                    </div>
                  ),
                });
              })}
            </div>
          </div>

          {/* Правая часть — тариф + декоратор */}
          <div>
            {factory.createCard({
              children: (
                <>
                  <h3 className={`text-lg font-semibold mb-3 ${palette.text}`}>Тариф и опции</h3>
                  {/* Выбор тарифа — применяет Decorator на backend */}
                  <div className="flex flex-col gap-2 mb-4">
                    {TIERS.map(t => (
                      <TierButton
                        key={t}
                        onClick={() => setTier(t)}
                        className={`text-left justify-start border rounded-lg !px-3 !py-2 capitalize
                          ${tier === t
                            ? 'border-blue-500 text-blue-600 dark:border-indigo-400 dark:text-indigo-300 bg-blue-50 dark:bg-indigo-950'
                            : `${palette.border}`}`}
                      >
                        {t === 'basic' ? '📘 Basic' : t === 'premium' ? '🏆 Premium (+сертификат)' : '🚀 Enterprise (+всё)'}
                      </TierButton>
                    ))}
                  </div>

                  {/* DECORATOR результат с backend */}
                  {decorated && (
                    <div>
                      <p className={`text-sm font-medium mb-2 ${palette.text}`}>Функции тарифа:</p>
                      <ul className="text-sm flex flex-col gap-1">
                        {decorated.features.map((f, i) => (
                          <li key={i} className={`flex items-center gap-1 ${palette.textMuted}`}>
                            <span>✓</span> {f}
                          </li>
                        ))}
                      </ul>
                      <div className={`mt-3 pt-3 border-t ${palette.border}`}>
                        <p className={`text-lg font-bold ${palette.text}`}>
                          {decorated.price === 0 ? 'Бесплатно' : `${decorated.price} ₽`}
                        </p>
                        {decorated.hasCertificate && (
                          <p className="text-xs text-green-600 dark:text-emerald-400 mt-1">🎓 Включает сертификат</p>
                        )}
                      </div>
                    </div>
                  )}

                  <div className="mt-4">
                    {/* FACTORY: кнопка записи */}
                    <EnrollButton onClick={handleEnroll} className="w-full">
                      Записаться ({tier})
                    </EnrollButton>
                  </div>
                </>
              ),
            })}
          </div>
        </div>
      </main>
    </div>
  );
}
