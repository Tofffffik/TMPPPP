'use client';
/**
 * ПАТТЕРН: FACTORY (Button Factory)
 * ===================================
 * ButtonFactory создаёт кнопки по типу ('primary', 'secondary', 'danger', 'outline', 'icon').
 *
 * Добавить новый тип кнопки = добавить новый ключ в buttonRegistry.
 * Нет необходимости менять код страниц/компонентов, которые уже используют фабрику.
 *
 * Фабрика делегирует стилизацию активной фабрике темы (useTheme),
 * обеспечивая согласованность с Abstract Factory.
 */

import React from 'react';

export type ButtonType = 'primary' | 'secondary' | 'danger' | 'outline' | 'icon' | 'ghost';

export interface ButtonProps extends React.ButtonHTMLAttributes<HTMLButtonElement> {
  children: React.ReactNode;
  icon?: React.ReactNode;
  loading?: boolean;
}

// ── Реестр компонентов кнопок ─────────────────────────────────────────────────
// Добавить новый тип = добавить одну строку здесь.

const buttonRegistry: Record<ButtonType, React.FC<ButtonProps>> = {
  primary: ({ children, className = '', disabled, loading, ...props }) => (
    <button
      {...props}
      disabled={disabled || loading}
      className={`px-4 py-2 rounded-lg bg-blue-600 hover:bg-blue-700 dark:bg-indigo-500 dark:hover:bg-indigo-600
        text-white font-medium transition-colors duration-150 disabled:opacity-50 disabled:cursor-not-allowed
        ${className}`}
    >
      {loading ? <span className="inline-block animate-spin mr-1">⏳</span> : null}
      {children}
    </button>
  ),

  secondary: ({ children, className = '', ...props }) => (
    <button
      {...props}
      className={`px-4 py-2 rounded-lg bg-gray-100 hover:bg-gray-200 dark:bg-slate-700 dark:hover:bg-slate-600
        text-gray-800 dark:text-slate-100 font-medium transition-colors duration-150 ${className}`}
    >
      {children}
    </button>
  ),

  danger: ({ children, className = '', ...props }) => (
    <button
      {...props}
      className={`px-4 py-2 rounded-lg bg-red-500 hover:bg-red-600 dark:bg-red-600 dark:hover:bg-red-700
        text-white font-medium transition-colors duration-150 ${className}`}
    >
      {children}
    </button>
  ),

  outline: ({ children, className = '', ...props }) => (
    <button
      {...props}
      className={`px-4 py-2 rounded-lg border border-blue-600 text-blue-600 hover:bg-blue-50
        dark:border-indigo-400 dark:text-indigo-400 dark:hover:bg-indigo-950
        bg-transparent font-medium transition-colors duration-150 ${className}`}
    >
      {children}
    </button>
  ),

  icon: ({ children, icon, className = '', ...props }) => (
    <button
      {...props}
      className={`inline-flex items-center gap-2 px-3 py-2 rounded-lg bg-gray-100 hover:bg-gray-200
        dark:bg-slate-700 dark:hover:bg-slate-600 text-gray-700 dark:text-slate-200
        font-medium transition-colors duration-150 ${className}`}
    >
      {icon && <span>{icon}</span>}
      {children}
    </button>
  ),

  ghost: ({ children, className = '', ...props }) => (
    <button
      {...props}
      className={`px-4 py-2 rounded-lg hover:bg-gray-100 dark:hover:bg-slate-700
        text-gray-600 dark:text-slate-300 font-medium transition-colors duration-150 ${className}`}
    >
      {children}
    </button>
  ),
};

// ── Фабрика ───────────────────────────────────────────────────────────────────

/**
 * createButton(type) — возвращает React-компонент кнопки нужного типа.
 * Использование: const PrimaryBtn = createButton('primary');
 */
export function createButton(type: ButtonType): React.FC<ButtonProps> {
  const Component = buttonRegistry[type];
  if (!Component) {
    throw new Error(`ButtonFactory: неизвестный тип кнопки "${type}"`);
  }
  return Component;
}

/**
 * <Button btnType="primary" /> — удобный компонент-обёртка, использующий фабрику внутри.
 */
export function Button({ btnType, ...props }: ButtonProps & { btnType: ButtonType }) {
  const Component = createButton(btnType);
  return <Component {...props} />;
}
