import { isAxiosError } from 'axios';
import { redirect } from 'react-router';
import { authGetCurrentUser } from '~/api/backend/api-client/api-client';

export async function clientLoader() {
  try {
    const response = await authGetCurrentUser();

    // 認証済みの場合は、認証済みページのホームへリダイレクト
    if (response) {
      return redirect('/home');
    }
  } catch (error) {
    // 未認証の場合は、ログインページにリダイレクト
    if (
      isAxiosError(error) &&
      error.response &&
      error.response.status === 401
    ) {
      return redirect('/login');
    }
    return null;
  }
}

export default function AuthenticatedRoute() {
  return <div>route</div>;
}
