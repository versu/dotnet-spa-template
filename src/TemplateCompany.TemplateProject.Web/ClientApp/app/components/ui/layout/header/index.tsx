import type { HTMLAttributes } from 'react';
import { useState, useEffect } from 'react';
import { cn } from '~/utils/utils';
import { SidebarTrigger } from '~/components/ui/shadcn/sidebar';
import { Separator } from '~/components/ui/shadcn/separator';

interface HeaderProps extends HTMLAttributes<HTMLElement> {
  /**
   * ヘッダーを固定するか
   */
  fixed?: boolean;

  ref?: React.Ref<HTMLElement>;
}

export const Header = ({
  className,
  fixed,
  children,
  ...props
}: HeaderProps) => {
  // スクロールオフセットを追跡するための状態
  const [offset, setOffset] = useState(0);

  useEffect(() => {
    // スクロール位置に基づいてオフセット状態を更新する関数
    const onScroll = () => {
      setOffset(document.body.scrollTop || document.documentElement.scrollTop);
    };

    // ドキュメントにスクロールリスナーを追加
    document.addEventListener('scroll', onScroll, { passive: true });

    // コンポーネントのアンマウント時にイベントリスナーをクリーンアップ
    return () => document.removeEventListener('scroll', onScroll);
  }, []);

  return (
    <header
      // プロパティと状態に基づいて動的にクラスを適用
      className={cn(
        `
          flex h-16 items-center gap-3 bg-background p-4
          sm:gap-4
        `, // 基本スタイル
        // fixed && "header-fixed peer/header fixed z-50 w-[inherit] rounded-md", // ヘッダーが固定されている場合のスタイル
        fixed && 'sticky top-0 z-50 w-[inherit] rounded-md', // ヘッダーが固定されている場合のスタイル
        offset > 10 && fixed ? 'shadow' : 'shadow-none', // 10px以上スクロールされ、かつ固定されている場合にシャドウを適用
        className,
      )}
      {...props}
    >
      {/* サイドバートリガーボタン */}
      <SidebarTrigger
        variant="outline"
        className={`
          scale-125
          sm:scale-100
        `}
      />
      {/* 垂直セパレーター */}
      <Separator orientation="vertical" className="h-6" />
      {/* Headerコンポーネントに渡された子要素をレンダリング */}
      {children}
    </header>
  );
};

// Headerコンポーネントの表示名を設定
Header.displayName = 'Header';
