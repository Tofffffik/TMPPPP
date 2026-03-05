'use client';
import { useEffect, useState } from 'react';
import { useTheme } from '@/lib/theme';
import { Navbar } from '../components/layout/Navbar';
import { CourseCard } from '../components/CourseCard';
import { coursesApi, enrollmentsApi, type CourseDto } from '@/lib/api';
import { createButton } from '../components/ui/buttons/ButtonFactory';

// FACTORY: создание кнопки фильтрации
const FilterButton = createButton('ghost');

export default function CoursesPage() {
  const { factory } = useTheme();
  const palette = factory.getPalette();
  const [courses, setCourses] = useState<CourseDto[]>([]);
  const [filtered, setFiltered] = useState<CourseDto[]>([]);
  const [search, setSearch] = useState('');
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    coursesApi.getAll()
      .then(data => { setCourses(data); setFiltered(data); })
      .finally(() => setLoading(false));
  }, []);

  useEffect(() => {
    const q = search.toLowerCase();
    setFiltered(
      courses.filter(c =>
        c.title.toLowerCase().includes(q) ||
        c.description.toLowerCase().includes(q) ||
        c.tags.some(t => t.toLowerCase().includes(q))
      )
    );
  }, [search, courses]);

  const handleEnroll = async (courseId: string) => {
    try {
      await enrollmentsApi.enroll(courseId);
      alert('Успешно записались на курс!');
    } catch (e: any) {
      alert(e.message);
    }
  };

  return (
    <div className={`min-h-screen ${palette.bg}`}>
      <Navbar currentPath="/courses" />
      <main className="max-w-6xl mx-auto px-6 py-10">
        <div className="flex flex-col md:flex-row md:items-center justify-between gap-4 mb-8">
          <h1 className={`text-3xl font-bold ${palette.text}`}>Каталог курсов</h1>
          <input
            type="text"
            placeholder="Поиск по курсам..."
            value={search}
            onChange={e => setSearch(e.target.value)}
            className={`px-4 py-2 rounded-lg border ${palette.inputBorder} ${palette.inputBg}
              ${palette.text} focus:outline-none focus:ring-2 focus:ring-blue-500 dark:focus:ring-indigo-400
              w-full md:w-72`}
          />
        </div>

        {loading ? (
          <p className={palette.textMuted}>Загрузка...</p>
        ) : filtered.length === 0 ? (
          <p className={palette.textMuted}>Курсы не найдены.</p>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            {filtered.map(course => (
              /* ABSTRACT FACTORY + FACTORY в CourseCard */
              <CourseCard key={course.id} course={course} onEnroll={handleEnroll} />
            ))}
          </div>
        )}
      </main>
    </div>
  );
}
