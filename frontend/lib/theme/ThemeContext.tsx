'use client';
/**
 * ThemeContext — хранит текущую фабрику темы и предоставляет её компонентам.
 * Переключение темы = смена фабрики. Компоненты используют фабрику напрямую
 * через useTheme(), не зная ничего о конкретной теме (LightThemeFactory / DarkThemeFactory).
 */
import React, { createContext, useContext, useEffect, useState } from 'react';
import type { IThemeFactory } from './IThemeFactory';
import { LightThemeFactory } from './LightThemeFactory';
import { DarkThemeFactory } from './DarkThemeFactory';

const STORAGE_KEY = 'edtech_theme';

interface ThemeContextValue {
  factory: IThemeFactory;
  toggleTheme: () => void;
}

const ThemeContext = createContext<ThemeContextValue>({
  factory: new LightThemeFactory(),
  toggleTheme: () => {},
});

export function ThemeProvider({ children }: { children: React.ReactNode }) {
  const [factory, setFactory] = useState<IThemeFactory>(new LightThemeFactory());

  // Восстановить тему из localStorage при монтировании
  useEffect(() => {
    const saved = localStorage.getItem(STORAGE_KEY);
    if (saved === 'dark') setFactory(new DarkThemeFactory());
  }, []);

  // Применить класс 'dark' на <html> для TailwindCSS dark mode
  useEffect(() => {
    document.documentElement.classList.toggle('dark', factory.themeName === 'dark');
    localStorage.setItem(STORAGE_KEY, factory.themeName);
  }, [factory.themeName]);

  const toggleTheme = () => {
    setFactory(prev =>
      prev.themeName === 'light' ? new DarkThemeFactory() : new LightThemeFactory()
    );
  };

  return (
    <ThemeContext.Provider value={{ factory, toggleTheme }}>
      {children}
    </ThemeContext.Provider>
  );
}

/** Hook для получения текущей фабрики темы из любого компонента. */
export function useTheme(): ThemeContextValue {
  return useContext(ThemeContext);
}
