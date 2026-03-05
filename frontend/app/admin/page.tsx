'use client';
import { useEffect, useState } from 'react';
import { useTheme } from '@/lib/theme';
import { Navbar, Sidebar } from '../components/layout/Navbar';
import { coursesApi, type CourseDto } from '@/lib/api';
import { createButton } from '../components/ui/buttons/ButtonFactory';

// FACTORY: создание кнопок для админки
const CreateButton = createButton('primary');    // Создать курс/урок
const SaveButton = createButton('primary');      // Сохранить
const DeleteButton = createButton('danger');     // Удалить
const CancelButton = createButton('secondary');  // Отмена

export default function AdminPage() {
  const { factory } = useTheme();
  const palette = factory.getPalette();
  const [courses, setCourses] = useState<CourseDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [form, setForm] = useState({ title: '', description: '', tags: '' });
  const [saving, setSaving] = useState(false);

  useEffect(() => {
    coursesApi.getAll()
      .then(setCourses)
      .finally(() => setLoading(false));
  }, []);

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault();
    setSaving(true);
    try {
      const newCourse = await coursesApi.create({
        title: form.title,
        description: form.description,
        tags: form.tags.split(',').map(t => t.trim()).filter(Boolean),
      });
      setCourses(prev => [newCourse, ...prev]);
      setForm({ title: '', description: '', tags: '' });
      setShowForm(false);
    } catch (e: any) {
      alert(e.message || 'Ошибка создания курса. Убедитесь, что вы авторизованы как Teacher/Admin.');
    } finally {
      setSaving(false);
    }
  };

  const handleDelete = async (id: string) => {
    if (!confirm('Удалить курс?')) return;
    try {
      await coursesApi.delete(id);
      setCourses(prev => prev.filter(c => c.id !== id));
    } catch (e: any) {
      alert(e.message);
    }
  };

  const handlePublish = async (id: string, current: boolean) => {
    try {
      const updated = await coursesApi.update(id, { isPublished: !current });
      setCourses(prev => prev.map(c => c.id === id ? updated : c));
    } catch (e: any) {
      alert(e.message);
    }
  };

  const inputClass = `w-full px-3 py-2 rounded-lg border ${palette.inputBorder} ${palette.inputBg}
    ${palette.text} focus:outline-none focus:ring-2 focus:ring-blue-500 dark:focus:ring-indigo-400`;

  return (
    <div className={`min-h-screen ${palette.bg}`}>
      <Navbar currentPath="/admin" />
      <div className="flex">
        <Sidebar currentPath="/admin" />
        <main className="flex-1 px-8 py-10">
          <div className="flex items-center justify-between mb-8">
            <h1 className={`text-3xl font-bold ${palette.text}`}>⚙️ Управление курсами</h1>
            {/* FACTORY: кнопка "Создать курс" */}
            <CreateButton onClick={() => setShowForm(true)}>+ Создать курс</CreateButton>
          </div>

          {/* Форма создания */}
          {showForm && factory.createCard({
            className: 'mb-6',
            children: (
              <form onSubmit={handleCreate}>
                <h2 className={`text-lg font-semibold mb-4 ${palette.text}`}>Новый курс</h2>
                <div className="flex flex-col gap-4">
                  <div>
                    <label className={`block text-sm font-medium mb-1 ${palette.text}`}>Название</label>
                    <input
                      className={inputClass}
                      value={form.title} required
                      onChange={e => setForm(p => ({ ...p, title: e.target.value }))}
                      placeholder="Введите название курса"
                    />
                  </div>
                  <div>
                    <label className={`block text-sm font-medium mb-1 ${palette.text}`}>Описание</label>
                    <textarea
                      className={`${inputClass} min-h-[80px] resize-none`}
                      value={form.description} required
                      onChange={e => setForm(p => ({ ...p, description: e.target.value }))}
                      placeholder="Опишите курс..."
                    />
                  </div>
                  <div>
                    <label className={`block text-sm font-medium mb-1 ${palette.text}`}>Теги (через запятую)</label>
                    <input
                      className={inputClass}
                      value={form.tags}
                      onChange={e => setForm(p => ({ ...p, tags: e.target.value }))}
                      placeholder="csharp, beginner, dotnet"
                    />
                  </div>
                  <div className="flex gap-3">
                    {/* FACTORY: кнопки действий */}
                    <SaveButton type="submit" loading={saving}>Сохранить</SaveButton>
                    <CancelButton type="button" onClick={() => setShowForm(false)}>Отмена</CancelButton>
                  </div>
                </div>
              </form>
            ),
          })}

          {/* Таблица курсов */}
          {loading ? (
            <p className={palette.textMuted}>Загрузка...</p>
          ) : (
            <div className="overflow-x-auto rounded-xl border ${palette.border}">
              <table className="w-full text-sm">
                <thead>
                  <tr className={`${palette.surface} border-b ${palette.border}`}>
                    {['Название', 'Преподаватель', 'Уроков', 'Тегов', 'Статус', 'Действия'].map(h => (
                      <th key={h} className={`px-4 py-3 text-left font-medium ${palette.textMuted}`}>{h}</th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  {courses.map((course, i) => (
                    <tr
                      key={course.id}
                      className={`border-b ${palette.border} ${i % 2 === 0 ? palette.surface : palette.bg}
                        hover:bg-gray-50 dark:hover:bg-slate-700 transition-colors`}
                    >
                      <td className={`px-4 py-3 font-medium ${palette.text}`}>
                        <a href={`/courses/${course.id}`} className="hover:underline">{course.title}</a>
                      </td>
                      <td className={`px-4 py-3 ${palette.textMuted}`}>{course.teacherUsername}</td>
                      <td className={`px-4 py-3 ${palette.textMuted}`}>{course.lessonCount}</td>
                      <td className={`px-4 py-3 ${palette.textMuted}`}>{course.tags.join(', ')}</td>
                      <td className="px-4 py-3">
                        <button
                          onClick={() => handlePublish(course.id, course.isPublished)}
                          className={`text-xs px-2 py-1 rounded-full font-medium cursor-pointer
                            ${course.isPublished
                              ? 'bg-green-100 text-green-700 dark:bg-green-900 dark:text-green-300'
                              : 'bg-gray-100 text-gray-600 dark:bg-slate-700 dark:text-slate-400'}`}
                        >
                          {course.isPublished ? 'Опубликован' : 'Черновик'}
                        </button>
                      </td>
                      <td className="px-4 py-3">
                        <div className="flex gap-2">
                          {/* FACTORY: кнопка "Удалить" */}
                          <DeleteButton onClick={() => handleDelete(course.id)} className="!px-3 !py-1 text-xs">
                            Удалить
                          </DeleteButton>
                        </div>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
              {courses.length === 0 && (
                <div className={`py-12 text-center ${palette.textMuted}`}>Курсов пока нет.</div>
              )}
            </div>
          )}
        </main>
      </div>
    </div>
  );
}
