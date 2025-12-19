import { Outlet, redirect } from 'react-router';
import { authGetCurrentUser } from '~/api/backend/api-client/api-client';

export async function clientLoader() {
  try {
    await authGetCurrentUser();
    // 認証済みの場合は、認証済みページのホームへリダイレクト
    return redirect('/home');
  } catch {
    return null;
  }
}

export default function Index() {
  return (
    <div>
      <Outlet />
    </div>
  );
}
