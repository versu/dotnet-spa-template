import type { ComponentProps, ElementType, ReactNode } from 'react';
import { NavLink, useLocation } from 'react-router';
import { ChevronRight } from 'lucide-react';
import {
  Collapsible,
  CollapsibleContent,
  CollapsibleTrigger,
} from '~/components/ui/shadcn/collapsible';
import {
  Sidebar as SidebarPrimitive,
  SidebarContent as SidebarContentPrimitive,
  SidebarGroup as SidebarGroupPrimitive,
  SidebarGroupLabel as SidebarGroupLabelPrimitive,
  SidebarHeader as SidebarHeaderPrimitive,
  SidebarMenu as SidebarMenuPrimitive,
  SidebarMenuButton as SidebarMenuButtonPrimitive,
  SidebarMenuItem as SidebarMenuItemPrimitive,
  SidebarMenuSub as SidebarMenuSubPrimitive,
  SidebarMenuSubButton as SidebarMenuSubButtonPrimitive,
  SidebarMenuSubItem as SidebarMenuSubItemPrimitive,
  SidebarRail as SidebarRailPrimitive,
  useSidebar,
} from '~/components/ui/shadcn/sidebar';
import { Badge } from '~/components/ui/shadcn/badge';
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '~/components/ui/shadcn/dropdown-menu';

/**
 * メニューアイテムに共通するプロパティ
 */
type NavItemBase = {
  /**
   * メニューアイテムのタイトル
   */
  title: string;

  /**
   * メニューアイテムのアイコン
   */
  icon?: ElementType;

  /**
   * メニューアイテム横に表示するパッジ
   */
  badge?: string;
};

/**
 * リンクメニューアイテム
 * 単一のリンクであり、サブアイテムを持つことはない
 */
type NavLink = NavItemBase & {
  /**
   * メニューアイテムのリンク先
   */
  url: string;

  /**
   * サブアイテムを持つことはない
   */
  items?: never;
};

/**
 * 開閉可能なメニューアイテム
 * サブアイテムを持ち、単一のリンクではない
 */
type NavCollapsible = NavItemBase & {
  /**
   * サブメニューアイテムのリスト
   */
  items: NavLink[];

  /**
   * リンク先は持たない
   */
  url?: never;
};

/**
 * ナビゲーションアイテム
 * リンクメニューアイテムまたは開閉可能なメニューアイテム
 */
type NavItem = NavLink | NavCollapsible;

/**
 * ナビゲーショングループ(メニューアイテムのグループ)
 * 複数のナビゲーションアイテムを含む
 */
type NavGroup = {
  title: string;
  items: NavItem[];
};

/**
 * サイドバーのプロパティ
 * ヘッダーとナビゲーショングループを含む
 */
export type SidebarProps = ComponentProps<typeof SidebarPrimitive> & {
  header: {
    icon: ElementType;
    title: string;
  };
  groups: NavGroup[];
  footerElement?: ReactNode;
};

export const Sidebar = ({
  header,
  groups,
  footerElement,
  ...props
}: SidebarProps) => {
  return (
    <SidebarPrimitive collapsible="icon" variant="floating" {...props}>
      <SidebarHeaderPrimitive>
        <SidebarMenuPrimitive>
          <SidebarMenuItemPrimitive>
            <SidebarMenuButtonPrimitive
              size="lg"
              className={`
                data-[state=open]:bg-sidebar-accent
                data-[state=open]:text-sidebar-accent-foreground
              `}
            >
              <div
                className={`
                  flex aspect-square size-8 items-center justify-center
                  rounded-lg bg-sidebar-primary text-sidebar-primary-foreground
                `}
              >
                <header.icon className="size-4" />
              </div>
              <div className="grid flex-1 text-left text-sm leading-tight">
                <span className="truncate font-semibold">{header.title}</span>
                {/* サブタイトルなどが入る予定 */}
                <span className="truncate text-xs"></span>{' '}
              </div>
            </SidebarMenuButtonPrimitive>
          </SidebarMenuItemPrimitive>
        </SidebarMenuPrimitive>
      </SidebarHeaderPrimitive>
      <SidebarContentPrimitive>
        {groups.map((group) => (
          <NavGroup key={group.title} {...group} />
        ))}
      </SidebarContentPrimitive>
      {/* <SidebarFooterPrimitive>
        {user && <NavUser user={user} />}
      </SidebarFooterPrimitive> */}
      {footerElement}
      <SidebarRailPrimitive />
    </SidebarPrimitive>
  );
};

// ナビゲーショングループコンポーネント
export function NavGroup({ title, items }: NavGroup) {
  const { state } = useSidebar();
  // const href = useLocation({ select: (location) => location.href });
  const { pathname } = useLocation();
  const href = pathname;
  return (
    <SidebarGroupPrimitive>
      <SidebarGroupLabelPrimitive>{title}</SidebarGroupLabelPrimitive>
      <SidebarMenuPrimitive>
        {items.map((item) => {
          const key = `${item.title}-${item.url}`;

          // サブアイテムがない場合
          if (!item.items)
            return <SidebarMenuLink key={key} item={item} href={href} />;

          // サイドバーが折りたたまれている場合
          if (state === 'collapsed')
            return (
              <SidebarMenuCollapsedDropdown key={key} item={item} href={href} />
            );

          // サイドバーが展開されている場合
          return <SidebarMenuCollapsible key={key} item={item} href={href} />;
        })}
      </SidebarMenuPrimitive>
    </SidebarGroupPrimitive>
  );
}

/**
 * メニューアイテム横に表示するバッジ
 */
const NavBadge = ({ children }: { children: ReactNode }) => (
  <Badge className="rounded-full px-1 py-0 text-xs">{children}</Badge>
);

/**
 * サイドバーメニューリンク
 */
const SidebarMenuLink = ({ item }: { item: NavLink; href: string }) => {
  const { setOpenMobile } = useSidebar();
  return (
    <SidebarMenuItemPrimitive>
      <SidebarMenuButtonPrimitive asChild tooltip={item.title}>
        <NavLink
          to={item.url}
          onClick={() => setOpenMobile(false)}
          className="[&.active]:bg-sidebar-accent"
        >
          {item.icon && <item.icon />}
          <span>{item.title}</span>
          {item.badge && <NavBadge>{item.badge}</NavBadge>}
        </NavLink>
      </SidebarMenuButtonPrimitive>
    </SidebarMenuItemPrimitive>
  );
};

/**
 * 折りたたみ可能なサイドバーメニュー
 * サイドバーが展開されている状態で表示される
 */
const SidebarMenuCollapsible = ({
  item,
  href,
}: {
  item: NavCollapsible;
  href: string;
}) => {
  const { setOpenMobile } = useSidebar();
  return (
    <Collapsible
      asChild
      defaultOpen={checkIsActive(href, item, true)}
      className="group/collapsible"
    >
      <SidebarMenuItemPrimitive>
        <CollapsibleTrigger asChild>
          <SidebarMenuButtonPrimitive tooltip={item.title}>
            {item.icon && <item.icon />}
            <span>{item.title}</span>
            {item.badge && <NavBadge>{item.badge}</NavBadge>}
            <ChevronRight
              className={`
                ml-auto transition-transform duration-200
                group-data-[state=open]/collapsible:rotate-90
              `}
            />
          </SidebarMenuButtonPrimitive>
        </CollapsibleTrigger>
        <CollapsibleContent className="CollapsibleContent">
          <SidebarMenuSubPrimitive>
            {item.items.map((subItem) => (
              <SidebarMenuSubItemPrimitive key={subItem.title}>
                <SidebarMenuSubButtonPrimitive
                  asChild
                  // isActive={checkIsActive(href, subItem)}
                >
                  <NavLink
                    to={subItem.url}
                    onClick={() => setOpenMobile(false)}
                    className="[&.active]:bg-sidebar-accent"
                  >
                    {subItem.icon && <subItem.icon />}
                    <span>{subItem.title}</span>
                    {subItem.badge && <NavBadge>{subItem.badge}</NavBadge>}
                  </NavLink>
                </SidebarMenuSubButtonPrimitive>
              </SidebarMenuSubItemPrimitive>
            ))}
          </SidebarMenuSubPrimitive>
        </CollapsibleContent>
      </SidebarMenuItemPrimitive>
    </Collapsible>
  );
};

/**
 * サイドバーが閉じている状態で表示されるサイドバーメニュー
 */
const SidebarMenuCollapsedDropdown = ({
  item,
  href,
}: {
  item: NavCollapsible;
  href: string;
}) => {
  return (
    <SidebarMenuItemPrimitive>
      <DropdownMenu>
        <DropdownMenuTrigger asChild>
          <SidebarMenuButtonPrimitive
            tooltip={item.title}
            isActive={checkIsActive(href, item)}
          >
            {item.icon && <item.icon />}
            <span>{item.title}</span>
            {item.badge && <NavBadge>{item.badge}</NavBadge>}
            <ChevronRight
              className={`
                ml-auto transition-transform duration-200
                group-data-[state=open]/collapsible:rotate-90
              `}
            />
          </SidebarMenuButtonPrimitive>
        </DropdownMenuTrigger>
        <DropdownMenuContent side="right" align="start" sideOffset={4}>
          <DropdownMenuLabel>
            {item.title} {item.badge ? `(${item.badge})` : ''}
          </DropdownMenuLabel>
          <DropdownMenuSeparator />
          {item.items.map((sub) => (
            <DropdownMenuItem key={`${sub.title}-${sub.url}`} asChild>
              <NavLink to={sub.url} className="[&.active]:bg-sidebar-accent">
                {sub.icon && <sub.icon />}
                <span className="max-w-52 text-wrap">{sub.title}</span>
                {sub.badge && (
                  <span className="ml-auto text-xs">{sub.badge}</span>
                )}
              </NavLink>
            </DropdownMenuItem>
          ))}
        </DropdownMenuContent>
      </DropdownMenu>
    </SidebarMenuItemPrimitive>
  );
};

function checkIsActive(href: string, item: NavItem, mainNav = false) {
  return (
    href === item.url || // /endpint?search=param
    href.split('?')[0] === item.url || // endpoint
    !!item?.items?.filter((i) => i.url === href).length || // if child nav is active
    (mainNav &&
      href.split('/')[1] !== '' &&
      href.split('/')[1] === item?.url?.split('/')[1])
  );
}
