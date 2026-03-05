'use client';
import { useEffect, useState } from 'react';
import { useParams } from 'next/navigation';
import { useTheme } from '@/lib/theme';
import { Navbar } from '../../components/layout/Navbar';
import { lessonsApi, type LessonDto } from '@/lib/api';
import { createButton } from '../../components/ui/buttons/ButtonFactory';

// FACTORY: кнопки для страницы урока
const CompleteButton = createButton('primary');
const BackButton = createButton('secondary');

export default function LessonPage() {
  const { id } = useParams<{ id: string }>();
  const { factory } = useTheme();
  const palette = factory.getPalette();
  const [lesson, setLesson] = useState<LessonDto | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // Урок ищем без courseId — используем mock для демо
    // В реальном приложении маршрут содержал бы courseId
    setLoading(false);
    setLesson({
      id: id as string,
      title: 'Пример урока',
      content: 'Это текстовое содержимое урока. В реальном приложении контент ' +
        'будет загружаться с сервера через API.',
      videoUrl: 'https://www.youtube.com/embed/dQw4w9WgXcQ',
      homeworkDescription: 'Напишите программу, которая выводит "Hello, EdTech!" в консоль.',
      orderIndex: 0,
      testCount: 1,
    });
  }, [id]);

  if (loading) return <div className={`min-h-screen ${palette.bg}`} />;
  if (!lesson) return <div className={`min-h-screen ${palette.bg}`}><p className="p-8">Урок не найден.</p></div>;

  return (
    <div className={`min-h-screen ${palette.bg}`}>
      <Navbar currentPath="/courses" />
      <main className="max-w-4xl mx-auto px-6 py-10">
        <div className="flex items-center gap-4 mb-6">
          {/* FACTORY: кнопка "Назад" */}
          <BackButton onClick={() => window.history.back()}>← Назад</BackButton>
          <h1 className={`text-2xl font-bold ${palette.text}`}>{lesson.title}</h1>
        </div>

        {/* Видео (если есть) */}
        {lesson.videoUrl && factory.createCard({
          className: 'mb-6 overflow-hidden !p-0',
          children: (
            <iframe
              src={lesson.videoUrl}
              className="w-full aspect-video"
              allowFullScreen
              title={lesson.title}
            />
          ),
        })}

        {/* Текстовый контент */}
        {factory.createCard({
          className: 'mb-6',
          children: (
            <>
              <h2 className={`text-lg font-semibold mb-3 ${palette.text}`}>Материал урока</h2>
              <p className={`leading-relaxed ${palette.textMuted}`}>{lesson.content}</p>
            </>
          ),
        })}

        {/* Домашнее задание */}
        {lesson.homeworkDescription && factory.createCard({
          className: 'mb-6 border-l-4 border-blue-500 dark:border-indigo-400',
          children: (
            <>
              <h2 className={`text-lg font-semibold mb-2 ${palette.text}`}>📝 Домашнее задание</h2>
              <p className={palette.textMuted}>{lesson.homeworkDescription}</p>
            </>
          ),
        })}

        {/* Тест (заглушка) */}
        {lesson.testCount > 0 && factory.createCard({
          className: 'mb-6',
          children: (
            <>
              <h2 className={`text-lg font-semibold mb-3 ${palette.text}`}>📊 Тест к уроку</h2>
              <p className={`mb-3 text-sm ${palette.textMuted}`}>
                К этому уроку прикреплён тест. Пройдите его, чтобы закрепить материал.
              </p>
              <div className="flex items-center gap-3 p-4 rounded-lg bg-blue-50 dark:bg-indigo-950 border border-blue-200 dark:border-indigo-800">
                <div className="flex-1">
                  <p className={`font-medium ${palette.text}`}>Тест: Проверка знаний</p>
                  <p className={`text-xs ${palette.textMuted}`}>10 вопросов · Порог прохождения: 70%</p>
                </div>
                {/* FACTORY: кнопка пройти тест */}
                <CompleteButton>Пройти тест</CompleteButton>
              </div>
            </>
          ),
        })}

        <div className="flex gap-3">
          <BackButton onClick={() => window.history.back()}>Назад к курсу</BackButton>
          {/* FACTORY: кнопка завершить урок */}
          <CompleteButton>✓ Отметить как пройденный</CompleteButton>
        </div>
      </main>
    </div>
  );
}
