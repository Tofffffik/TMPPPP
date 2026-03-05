'use client';
import { useEffect, useState } from 'react';
import { useTheme } from '@/lib/theme';
import { Navbar } from './components/layout/Navbar';
import { CourseCard } from './components/CourseCard';
import { coursesApi, enrollmentsApi, type CourseDto } from '@/lib/api';
import { createButton } from './components/ui/buttons/ButtonFactory';

// FACTORY: создание кнопок для главной страницы
const StartButton = createButton('primary');
const BrowseButton = createButton('outline');

export default function HomePage() {
  const { factory } = useTheme();
  const palette = factory.getPalette();
  const [courses, setCourses] = useState<CourseDto[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    coursesApi.getAll()
      .then(data => setCourses(data.slice(0, 6)))
      .catch(console.error)
      .finally(() => setLoading(false));
  }, []);

  const handleEnroll = async (courseId: string) => {
    try {
      await enrollmentsApi.enroll(courseId);
      alert('Вы успешно записались на курс!');
    } catch (e: any) {
      alert(e.message ?? 'Ошибка записи');
    }
  };

  return (
    <div className={`min-h-screen ${palette.bg}`}>
      <Navbar currentPath="/" />

      {/* Hero секция */}
      <section className={`py-20 px-6 text-center ${palette.surface}`}>
        <h1 className={`text-4xl font-bold mb-4 ${palette.text}`}>
          Учись. Развивайся. Достигай.
        </h1>
        <p className={`text-xl mb-8 max-w-2xl mx-auto ${palette.textMuted}`}>
          Платформа онлайн-обучения с курсами, тестами и трекингом прогресса.
          Архитектура построена на паттернах Singleton, Decorator, Builder,
          Factory и Abstract Factory.
        </p>
        <div className="flex gap-4 justify-center">
          {/* FACTORY: кнопки созданы через ButtonFactory */}
          <StartButton onClick={() => window.location.href = '/courses'}>
            Начать обучение
          </StartButton>
          <BrowseButton onClick={() => window.location.href = '/courses'}>
            Все курсы
          </BrowseButton>
        </div>
      </section>

      {/* Популярные курсы */}
      <section className="py-12 px-6 max-w-6xl mx-auto">
        <h2 className={`text-2xl font-bold mb-8 ${palette.text}`}>Популярные курсы</h2>

        {loading ? (
          <div className={`text-center py-12 ${palette.textMuted}`}>Загрузка курсов...</div>
        ) : courses.length === 0 ? (
          <div className={`text-center py-12 ${palette.textMuted}`}>
            Курсы пока не добавлены. Запустите backend и пополните базу данных.
          </div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {courses.map(course => (
              /* ABSTRACT FACTORY: CourseCard использует factory.createCard() */
              <CourseCard key={course.id} course={course} onEnroll={handleEnroll} />
            ))}
          </div>
        )}
      </section>

      {/* Блок "О платформе" */}
      <section className={`py-12 px-6 ${palette.surface} border-t ${palette.border}`}>
        <div className="max-w-4xl mx-auto">
          <h2 className={`text-2xl font-bold mb-6 ${palette.text}`}>Паттерны проектирования</h2>
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
            {[
              { name: 'Singleton', desc: 'UserSessionManager — единственный экземпляр для управления сессиями', layer: 'Backend' },
              { name: 'Decorator', desc: 'Динамическое расширение курсов: сертификаты, доп. материалы', layer: 'Backend' },
              { name: 'Builder + Director', desc: 'Пошаговая сборка учебного плана: Beginner / Intensive / Exam', layer: 'Backend' },
              { name: 'Factory', desc: 'ButtonFactory создаёт кнопки по типу без изменения компонентов', layer: 'Frontend' },
              { name: 'Abstract Factory', desc: 'LightThemeFactory / DarkThemeFactory — семейства UI-компонентов', layer: 'Frontend' },
            ].map(p => (
              /* ABSTRACT FACTORY: createCard из текущей фабрики */
              factory.createCard({
                key: p.name,
                children: (
                  <>
                    <div className="flex justify-between items-start mb-2">
                      <h3 className={`font-semibold ${palette.text}`}>{p.name}</h3>
                      <span className={`text-xs px-2 py-0.5 rounded-full ${
                        p.layer === 'Backend'
                          ? 'bg-purple-100 text-purple-700 dark:bg-purple-900 dark:text-purple-300'
                          : 'bg-blue-100 text-blue-700 dark:bg-blue-900 dark:text-blue-300'
                      }`}>{p.layer}</span>
                    </div>
                    <p className={`text-sm ${palette.textMuted}`}>{p.desc}</p>
                  </>
                ),
              })
            ))}
          </div>
        </div>
      </section>
    </div>
  );
}
