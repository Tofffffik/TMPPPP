import type { Metadata } from 'next';
import './globals.css';
import { ThemeProvider } from '@/lib/theme';

export const metadata: Metadata = {
  title: 'EdTech Platform',
  description: 'Онлайн-платформа обучения с паттернами проектирования',
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="ru" suppressHydrationWarning>
      <body>
        {/*
          ThemeProvider хранит текущую фабрику (LightThemeFactory | DarkThemeFactory).
          Все дочерние компоненты получают фабрику через useTheme().
          Это ядро паттерна Abstract Factory на фронтенде.
        */}
        <ThemeProvider>
          {children}
        </ThemeProvider>
      </body>
    </html>
  );
}
