/**
 * ПАТТЕРН: ABSTRACT FACTORY — Тематизация UI
 * ===========================================
 * IThemeFactory — абстрактная фабрика, объявляющая семейство связанных продуктов.
 * Каждый продукт — компонент или стили в рамках одной темы.
 *
 * Две конкретные фабрики:
 *   - LightThemeFactory  → светлые компоненты / палитра
 *   - DarkThemeFactory   → тёмные компоненты / палитра
 *
 * Переключение темы сводится к замене фабрики в ThemeContext.
 * Вся UI-система автоматически получает новый набор стилей/компонентов.
 */

import type { ReactNode, ButtonHTMLAttributes, HTMLAttributes } from 'react';

// ── Типы продуктов (Products) ─────────────────────────────────────────────────

export interface Palette {
  bg: string;
  surface: string;
  border: string;
  text: string;
  textMuted: string;
  primary: string;
  primaryText: string;
  danger: string;
  success: string;
  card: string;
  navBg: string;
  navText: string;
  sidebarBg: string;
  sidebarText: string;
  inputBg: string;
  inputBorder: string;
}

export interface ThemeButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  children: ReactNode;
  variant?: 'primary' | 'secondary' | 'danger' | 'outline';
}

export interface ThemeCardProps extends HTMLAttributes<HTMLDivElement> {
  children: ReactNode;
  key?: React.Key;
}

export interface ThemeNavbarProps {
  username?: string;
  role?: string;
  onToggleTheme: () => void;
  onLogout: () => void;
}

export interface ThemeSidebarProps {
  links: { href: string; label: string }[];
  currentPath: string;
}

// ── Абстрактная фабрика ───────────────────────────────────────────────────────

export interface IThemeFactory {
  /** Возвращает цветовую палитру темы. */
  getPalette(): Palette;

  /** Создаёт кнопку в стиле темы. */
  createButton(props: ThemeButtonProps): React.ReactElement;

  /** Создаёт карточку в стиле темы. */
  createCard(props: ThemeCardProps): React.ReactElement;

  /** Создаёт навбар в стиле темы. */
  createNavbar(props: ThemeNavbarProps): React.ReactElement;

  /** Создаёт сайдбар в стиле темы. */
  createSidebar(props: ThemeSidebarProps): React.ReactElement;

  /** Идентификатор темы. */
  readonly themeName: 'light' | 'dark';
}
