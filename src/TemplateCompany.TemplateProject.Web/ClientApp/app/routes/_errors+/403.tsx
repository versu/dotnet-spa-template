import { Link } from 'react-router';
import { Button } from '~/components/ui/button';

export default function ForbiddenError() {
  return (
    <div className="h-svh">
      <div
        className={`
          m-auto flex h-full w-full flex-col items-center justify-center gap-2
        `}
      >
        <h1 className="text-[7rem] leading-tight font-bold">403</h1>
        <span className="font-medium">Access Forbidden</span>
        <p className="text-center text-muted-foreground">
          このページにアクセスするための権限がありません
        </p>
        <div className="mt-6 flex gap-4">
          <Button asChild>
            <Link to="/">ホーム画面へ戻る</Link>
          </Button>
        </div>
      </div>
    </div>
  );
}
