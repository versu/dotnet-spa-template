import { useNavigate } from 'react-router';
import { LogOut, ChevronsUpDown } from 'lucide-react';
import {
  SidebarFooter,
  SidebarMenu,
  SidebarMenuButton,
  SidebarMenuItem,
  useSidebar,
} from '~/components/ui/shadcn/sidebar';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '~/components/ui/shadcn/dropdown-menu';
import { Avatar, AvatarFallback } from '~/components/ui/shadcn/avatar';
import { useLogoutUsecase } from '~/usecase/auth/logoutUsecase';
import { errorToast } from '~/components/ui/toast';
import { useQueryClient } from '@tanstack/react-query';

export type Props = {
  userId: string;
  userName: string;
};

/**
 * ユーザーメニューコンポーネント
 * サイドバーフッターに表示されるユーザー情報とログアウトメニュー
 */
export const UserNavigation = ({ userId, userName }: Props) => {
  const navigate = useNavigate();
  const logoutUsecase = useLogoutUsecase();
  const { isMobile } = useSidebar();
  const queryClient = useQueryClient();

  const handleLogout = () => {
    logoutUsecase.execute({
      onSuccess: () => {
        queryClient.clear();
        navigate('/', { replace: true });
      },
      onError: () => {
        errorToast('ログアウトに失敗しました');
      },
    });
  };

  // ユーザー名のイニシャルを取得（最大2文字）
  const getInitials = (name: string) => {
    return name
      .split(' ')
      .map((n) => n[0])
      .join('')
      .toUpperCase()
      .slice(0, 2);
  };

  return (
    <SidebarFooter>
      <SidebarMenu>
        <SidebarMenuItem>
          <DropdownMenu>
            <DropdownMenuTrigger asChild>
              <SidebarMenuButton
                size="lg"
                className={`
                  data-[state=open]:bg-sidebar-accent
                  data-[state=open]:text-sidebar-accent-foreground
                `}
              >
                <Avatar className="h-8 w-8 rounded-lg">
                  <AvatarFallback className="rounded-lg">
                    {getInitials(userName)}
                  </AvatarFallback>
                </Avatar>
                <div className="grid flex-1 text-left text-sm leading-tight">
                  <span className="truncate font-semibold">{userName}</span>
                  <span className="truncate text-xs">{userId}</span>
                </div>
                <ChevronsUpDown className="ml-auto size-4" />
              </SidebarMenuButton>
            </DropdownMenuTrigger>
            <DropdownMenuContent
              className={`
                w-[--radix-dropdown-menu-trigger-width] min-w-56 rounded-lg
              `}
              side={isMobile ? 'bottom' : 'right'}
              align="end"
              sideOffset={4}
            >
              <DropdownMenuLabel className="p-0 font-normal">
                <div
                  className={`
                    flex items-center gap-2 px-1 py-1.5 text-left text-sm
                  `}
                >
                  <Avatar className="h-8 w-8 rounded-lg">
                    <AvatarFallback className="rounded-lg">
                      {getInitials(userName)}
                    </AvatarFallback>
                  </Avatar>
                  <div className="grid flex-1 text-left text-sm leading-tight">
                    <span className="truncate font-semibold">{userName}</span>
                    <span className="truncate text-xs">{userId}</span>
                  </div>
                </div>
              </DropdownMenuLabel>
              <DropdownMenuSeparator />
              <DropdownMenuItem
                onClick={handleLogout}
                className={`cursor-pointer`}
              >
                <LogOut className="mr-2 h-4 w-4" />
                ログアウト
              </DropdownMenuItem>
            </DropdownMenuContent>
          </DropdownMenu>
        </SidebarMenuItem>
      </SidebarMenu>
    </SidebarFooter>
  );
};
