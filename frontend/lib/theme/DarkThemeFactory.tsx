'use client';
/**
 * ПАТТЕРН: ABSTRACT FACTORY — Конкретная фабрика для тёмной темы.
 * Создаёт семейство UI-компонентов с тёмной палитрой (slate/zinc).
 */
import React from 'react';
import type {
  IThemeFactory, Palette,
  ThemeButtonProps, ThemeCardProps, ThemeNavbarProps, ThemeSidebarProps
} from './IThemeFactory';

export class DarkThemeFactory implements IThemeFactory {
  readonly themeName = 'dark' as const;

  getPalette(): Palette {
    return {
      bg: 'bg-slate-900',
      surface: 'bg-slate-800',
      border: 'border-slate-700',
      text: 'text-slate-100',
      textMuted: 'text-slate-400',
      primary: 'bg-indigo-500 hover:bg-indigo-600',
      primaryText: 'text-white',
      danger: 'bg-red-600 hover:bg-red-700',
      success: 'text-emerald-400',
      card: 'bg-slate-800 border border-slate-700 rounded-xl shadow-lg',
      navBg: 'bg-slate-900 border-b border-slate-700',
      navText: 'text-slate-100',
      sidebarBg: 'bg-slate-800 border-r border-slate-700',
      sidebarText: 'text-slate-300',
      inputBg: 'bg-slate-700',
      inputBorder: 'border-slate-600',
    };
  }

  createButton({ children, variant = 'primary', className = '', ...props }: ThemeButtonProps) {
    const variants = {
      primary: 'bg-indigo-500 hover:bg-indigo-600 text-white',
      secondary: 'bg-slate-700 hover:bg-slate-600 text-slate-100',
      danger: 'bg-red-600 hover:bg-red-700 text-white',
      outline: 'border border-indigo-400 text-indigo-400 hover:bg-indigo-950 bg-transparent',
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
        className={`bg-slate-800 border border-slate-700 rounded-xl shadow-lg p-6 ${className}`}
      >
        {children}
      </div>
    );
  }

  createNavbar({ username, role, onToggleTheme, onLogout }: ThemeNavbarProps) {
    return (
      <nav className="bg-slate-900 border-b border-slate-700 px-6 py-3 flex justify-between items-center">
        <a href="/" className="text-xl font-bold text-indigo-400">EdTech Platform</a>
        <div className="flex items-center gap-4">
          {username && (
            <span className="text-sm text-slate-300">
              {username} <span className="text-xs text-slate-500">({role})</span>
            </span>
          )}
          <button
            onClick={onToggleTheme}
            className="p-2 rounded-lg hover:bg-slate-700 text-slate-300 transition-colors"
            title="Switch to light mode"
          >
            ☀️
          </button>
          {username && (
            <button
              onClick={onLogout}
              className="text-sm text-red-400 hover:text-red-300"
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
      <aside className="w-56 bg-slate-800 border-r border-slate-700 min-h-screen p-4">
        <nav className="flex flex-col gap-1">
          {links.map((link) => (
            <a
              key={link.href}
              href={link.href}
              className={`px-3 py-2 rounded-lg text-sm font-medium transition-colors
                ${currentPath === link.href
                  ? 'bg-indigo-500 text-white'
                  : 'text-slate-300 hover:bg-slate-700'}`}
            >
              {link.label}
            </a>
          ))}
        </nav>
      </aside>
    );
  }
}
