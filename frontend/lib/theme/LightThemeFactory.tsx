'use client';
/**
 * ПАТТЕРН: ABSTRACT FACTORY — Конкретная фабрика для светлой темы.
 * Создаёт семейство UI-компонентов с белой/серой палитрой.
 */
import React from 'react';
import type {
  IThemeFactory, Palette,
  ThemeButtonProps, ThemeCardProps, ThemeNavbarProps, ThemeSidebarProps
} from './IThemeFactory';

export class LightThemeFactory implements IThemeFactory {
  readonly themeName = 'light' as const;

  getPalette(): Palette {
    return {
      bg: 'bg-gray-50',
      surface: 'bg-white',
      border: 'border-gray-200',
      text: 'text-gray-900',
      textMuted: 'text-gray-500',
      primary: 'bg-blue-600 hover:bg-blue-700',
      primaryText: 'text-white',
      danger: 'bg-red-500 hover:bg-red-600',
      success: 'text-green-600',
      card: 'bg-white border border-gray-200 rounded-xl shadow-sm',
      navBg: 'bg-white border-b border-gray-200',
      navText: 'text-gray-800',
      sidebarBg: 'bg-gray-100 border-r border-gray-200',
      sidebarText: 'text-gray-700',
      inputBg: 'bg-white',
      inputBorder: 'border-gray-300',
    };
  }

  createButton({ children, variant = 'primary', className = '', ...props }: ThemeButtonProps) {
    const variants = {
      primary: 'bg-blue-600 hover:bg-blue-700 text-white',
      secondary: 'bg-gray-100 hover:bg-gray-200 text-gray-800',
      danger: 'bg-red-500 hover:bg-red-600 text-white',
      outline: 'border border-blue-600 text-blue-600 hover:bg-blue-50 bg-transparent',
    };
    return (
      <button
        {...props}
        className={`px-4 py-2 rounded-lg font-medium transition-colors duration-150
          ${variants[variant]} ${className}`}
      >
        {children}
      </button>
    );
  }

  createCard({ children, className = '', ...props }: ThemeCardProps) {
    return (
      <div
        {...props}
        className={`bg-white border border-gray-200 rounded-xl shadow-sm p-6 ${className}`}
      >
        {children}
      </div>
    );
  }

  createNavbar({ username, role, onToggleTheme, onLogout }: ThemeNavbarProps) {
    return (
      <nav className="bg-white border-b border-gray-200 px-6 py-3 flex justify-between items-center">
        <a href="/" className="text-xl font-bold text-blue-600">EdTech Platform</a>
        <div className="flex items-center gap-4">
          {username && (
            <span className="text-sm text-gray-600">
              {username} <span className="text-xs text-gray-400">({role})</span>
            </span>
          )}
          <button
            onClick={onToggleTheme}
            className="p-2 rounded-lg hover:bg-gray-100 text-gray-600 transition-colors"
            title="Switch to dark mode"
          >
            🌙
          </button>
          {username && (
            <button
              onClick={onLogout}
              className="text-sm text-red-500 hover:text-red-700"
            >
              Выйти
            </button>
          )}
        </div>
      </nav>
    );
  }

  createSidebar({ links, currentPath }: ThemeSidebarProps) {
    return (
      <aside className="w-56 bg-gray-100 border-r border-gray-200 min-h-screen p-4">
        <nav className="flex flex-col gap-1">
          {links.map((link) => (
            <a
              key={link.href}
              href={link.href}
              className={`px-3 py-2 rounded-lg text-sm font-medium transition-colors
                ${currentPath === link.href
                  ? 'bg-blue-600 text-white'
                  : 'text-gray-700 hover:bg-gray-200'}`}
            >
              {link.label}
            </a>
          ))}
        </nav>
      </aside>
    );
  }
}
