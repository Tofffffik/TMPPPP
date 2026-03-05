'use client';
/**
 * Navbar — использует Abstract Factory (useTheme) для получения
 * компонента навбара из текущей фабрики темы.
 */
import { useTheme } from '@/lib/theme';
import { useRouter } from 'next/navigation';

interface NavbarProps {
  currentPath?: string;
}

export function Navbar({ currentPath }: NavbarProps) {
  const { factory, toggleTheme } = useTheme();

  let username: string | undefined;
  let role: string | undefined;

  if (typeof window !== 'undefined') {
    username = localStorage.getItem('edtech_username') ?? undefined;
    role = localStorage.getItem('edtech_role') ?? undefined;
  }

  const handleLogout = () => {
    localStorage.removeItem('edtech_token');
    localStorage.removeItem('edtech_username');
    localStorage.removeItem('edtech_role');
    localStorage.removeItem('edtech_userId');
    window.location.href = '/';
  };

  // AbstractFactory: createNavbar создаёт нужный компонент в стиле темы
  return factory.createNavbar({ username, role, onToggleTheme: toggleTheme, onLogout: handleLogout });
}

export function Sidebar({ currentPath = '/' }: { currentPath?: string }) {
  const { factory } = useTheme();

  const links = [
    { href: '/', label: '🏠 Главная' },
    { href: '/courses', label: '📚 Курсы' },
    { href: '/admin', label: '⚙️ Админка' },
  ];

  // AbstractFactory: createSidebar создаёт нужный компонент в стиле темы
  return factory.createSidebar({ links, currentPath });
}
