'use client';
/**
 * CourseCard использует Abstract Factory (createCard) для отображения
 * карточки курса в стиле текущей темы.
 */
import { useTheme } from '@/lib/theme';
import { createButton } from './ui/buttons/ButtonFactory';
import type { CourseDto } from '@/lib/api';

const EnrollButton = createButton('primary');      // FACTORY: кнопка "Записаться"
const ViewButton = createButton('outline');         // FACTORY: кнопка "Подробнее"

interface CourseCardProps {
  course: CourseDto;
  onEnroll?: (id: string) => void;
}

export function CourseCard({ course, onEnroll }: CourseCardProps) {
  const { factory } = useTheme();
  const palette = factory.getPalette();

  // Abstract Factory: createCard генерирует карточку в нужном стиле темы
  return factory.createCard({
    children: (
      <div className="flex flex-col h-full">
        <div className="flex items-start justify-between mb-2">
          <h3 className={`text-lg font-semibold ${palette.text}`}>{course.title}</h3>
          {course.isPublished && (
            <span className="text-xs px-2 py-0.5 rounded-full bg-green-100 text-green-700 dark:bg-green-900 dark:text-green-300">
              Опубликован
            </span>
          )}
        </div>
        <p className={`text-sm mb-3 flex-1 line-clamp-2 ${palette.textMuted}`}>
          {course.description}
        </p>
        <div className="flex flex-wrap gap-1 mb-3">
          {course.tags.map(tag => (
            <span key={tag}
              className="text-xs px-2 py-0.5 rounded-full bg-blue-100 text-blue-700 dark:bg-indigo-900 dark:text-indigo-300">
              {tag}
            </span>
          ))}
        </div>
        <div className={`text-xs mb-4 ${palette.textMuted}`}>
          👨‍🏫 {course.teacherUsername} · {course.lessonCount} уроков
        </div>
        <div className="flex gap-2 mt-auto">
          {/* FACTORY: используем фабричные кнопки */}
          <EnrollButton onClick={() => onEnroll?.(course.id)} className="flex-1">
            Записаться
          </EnrollButton>
          <ViewButton onClick={() => window.location.href = `/courses/${course.id}`} className="flex-1">
            Подробнее
          </ViewButton>
        </div>
      </div>
    ),
  });
}
