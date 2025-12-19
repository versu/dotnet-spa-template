import type { HTMLAttributes } from 'react';
import { cn } from '~/utils/utils';

interface MainProps extends HTMLAttributes<HTMLElement> {
  ref?: React.Ref<HTMLElement>;
  pageTitle?: string;
  pageDescription?: string;
}

/**
 * Mainコンポーネントは、ページのメインコンテンツを表示するためのレイアウトコンポーネントです。
 *
 * @param {string} pageTitle - ページのタイトルを表示します。
 * @param {string} pageDescription - ページの説明を表示します。
 * @param {React.ReactNode} children - メインコンテンツとして表示される子要素。
 * @param {object} props - その他のプロパティ。
 *
 * @returns {JSX.Element} ページのメインコンテンツを含む<main>要素を返します。
 */
export const Main = ({
  pageTitle,
  pageDescription,
  children,
  ...props
}: MainProps) => {
  return (
    <main className={cn('px-12 py-6')} {...props}>
      {pageTitle && (
        <div
          className={`
            mb-2 flex flex-wrap items-center justify-between space-y-2 gap-x-4
          `}
        >
          <div>
            <h2 className="text-3xl font-bold tracking-tight">{pageTitle}</h2>
            {pageDescription && (
              <p className="text-muted-foreground">{pageDescription}</p>
            )}
          </div>
        </div>
      )}
      {children}
    </main>
  );
};

Main.displayName = 'Main';
