import { isAxiosError } from 'axios';
import { CiBoxList } from 'react-icons/ci';
import { MdFactory } from 'react-icons/md';
import { Outlet, redirect } from 'react-router';
import { authGetCurrentUser } from '~/api/backend/api-client/api-client';
import { SidebarProvider } from '~/components/ui/shadcn/sidebar';
import type { SidebarProps } from '~/components/ui/sidebar';
import { Sidebar } from '~/components/ui/sidebar';
import { cn } from '~/utils/utils';
import { UserNavigation } from './user-navigation';
import type { Route } from './+types/_index';

const sidebarData: SidebarProps = {
  header: {
    icon: MdFactory,
    title: 'PsBee',
  },
  groups: [
    {
      title: 'メニュー',
      items: [
        {
          title: 'サンプル',
          url: 'sample',
          icon: CiBoxList,
        },
      ],
    },
  ],
};

export async function clientLoader() {
  try {
    const response = await authGetCurrentUser();
    return { userId: response.userId, userName: response.userName };
  } catch (error) {
    // 未認証の場合は、ログインページにリダイレクト
    if (
      isAxiosError(error) &&
      error.response &&
      error.response.status === 401
    ) {
      return redirect('/login');
    }

    throw error;
  }
}

export default function Layout({ loaderData }: Route.ComponentProps) {
  return (
    <SidebarProvider>
      <Sidebar
        header={sidebarData.header}
        groups={sidebarData.groups}
        footerElement={
          <UserNavigation
            userId={loaderData.userId}
            userName={loaderData.userName}
          />
        }
      />
      <div
        id="content"
        className={cn(
          'ml-auto w-full max-w-full',
          `
            peer-data-[state=collapsed]:w-[calc(100%-var(--sidebar-width-icon)-1rem)]
          `,
          'peer-data-[state=expanded]:w-[calc(100%-var(--sidebar-width))]',
          'transition-[width] duration-200 ease-linear',
          'flex h-svh flex-col',
          'group-data-[scroll-locked=1]/body:h-full',
          'group-data-[scroll-locked=1]/body:has-[main.fixed-main]:h-svh',
        )}
      >
        <Outlet />
      </div>
    </SidebarProvider>
  );
}
