import { isAxiosError } from 'axios';
import { redirect } from 'react-router';
import { authUserOnly } from '~/api/backend/api-client/api-client';

export async function clientLoader() {
  try {
    await authUserOnly();
  } catch (error) {
    if (
      isAxiosError(error) &&
      error.response &&
      error.response.status === 403
    ) {
      return redirect('/403');
    }
  }
}

export default function Layout() {
  return <div>UserOnlyPage</div>;
}
