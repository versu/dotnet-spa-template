import { useEffect } from 'react';
import { MdFactory } from 'react-icons/md';
import { useNavigate } from 'react-router';
import { ErrorMessages } from '~/components/ui/error-messages';
import { ServerErrorMessages } from '~/components/ui/server-error-messages';
import { Button } from '~/components/ui/shadcn/button';
import { Input } from '~/components/ui/shadcn/input';
import { Label } from '~/components/ui/shadcn/label';
import { Spinner } from '~/components/ui/shadcn/spinner';
import { useLoginUsecase } from '~/usecase/auth/loginUsecase';
import { useFieldUiState } from '~/utils/hooks/use-field-ui-state';
import {
  getLoginFormServerErrorMessages,
  getPasswordErrorMessages,
  getUserNameErrorMessages,
  useLoginFormStore,
} from './store';

export default function LoginPage() {
  const userName = useLoginFormStore((state) => state.userName);
  const setUserName = useLoginFormStore((state) => state.setUserName);
  const { canShowError: canShowUserNameError, onBlur: onUserNameBlur } =
    useFieldUiState();
  const userNameErrorMessages = useLoginFormStore(getUserNameErrorMessages);

  const password = useLoginFormStore((state) => state.password);
  const setPassword = useLoginFormStore((state) => state.setPassword);
  const { canShowError: canShowPasswordError, onBlur: onPasswordBlur } =
    useFieldUiState();
  const passwordErrorMessages = useLoginFormStore(getPasswordErrorMessages);

  const setLoginServerError = useLoginFormStore(
    (state) => state.setLoginServerError,
  );
  const loginServerErrorMessages = useLoginFormStore(
    getLoginFormServerErrorMessages,
  );

  const resetLoginFormValue = useLoginFormStore(
    (state) => state.resetFormValue,
  );
  const isFormValid = useLoginFormStore((state) => state.isFormValid);

  const navigate = useNavigate();
  const loginUsecase = useLoginUsecase();

  useEffect(() => {
    return () => {
      // コンポーネントアンマウント時にフォームの状態をリセット
      resetLoginFormValue();
    };
  }, [resetLoginFormValue]);

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    loginUsecase.execute(
      { userId: userName, password },
      {
        onSuccess: () => {
          navigate('/home');
        },
        onError: (error) => {
          setLoginServerError(error);
        },
      },
    );
  };

  return (
    <div className="flex min-h-screen items-center justify-center bg-gray-50">
      <div
        className={`
          w-full max-w-md space-y-8 rounded-lg border bg-white p-8 shadow-sm
        `}
      >
        {/* ヘッダー */}
        <div className="flex flex-col items-center space-y-2">
          <div
            className={`
              flex h-12 w-12 items-center justify-center rounded-lg bg-primary
              text-primary-foreground
            `}
          >
            <MdFactory className="h-6 w-6" />
          </div>
          <h1 className="text-2xl font-bold">PsBee</h1>
        </div>

        {/* ログインフォーム */}
        <form onSubmit={handleSubmit} className="space-y-6">
          {0 < loginServerErrorMessages.length && (
            <ServerErrorMessages
              serverErrorMessages={loginServerErrorMessages}
            />
          )}
          <div className="space-y-2">
            <Label htmlFor="userId">ユーザーID</Label>
            <Input
              id="userId"
              type="text"
              value={userName}
              onChange={(e) => setUserName(e.target.value)}
              onBlur={onUserNameBlur}
              placeholder="ユーザーIDを入力"
              autoComplete="username"
              disabled={loginUsecase.isPending}
            />
            {canShowUserNameError && (
              <ErrorMessages errorMessages={userNameErrorMessages} />
            )}
          </div>

          <div className="space-y-2">
            <Label htmlFor="password">パスワード</Label>
            <Input
              id="password"
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              onBlur={onPasswordBlur}
              placeholder="パスワードを入力"
              autoComplete="current-password"
              disabled={loginUsecase.isPending}
            />
            {canShowPasswordError && (
              <ErrorMessages errorMessages={passwordErrorMessages} />
            )}
          </div>

          <Button
            type="submit"
            className="w-full"
            disabled={!isFormValid() || loginUsecase.isPending}
          >
            {loginUsecase.isPending && <Spinner />}
            {loginUsecase.isPending ? 'ログイン中...' : 'ログイン'}
          </Button>
        </form>
      </div>
    </div>
  );
}
