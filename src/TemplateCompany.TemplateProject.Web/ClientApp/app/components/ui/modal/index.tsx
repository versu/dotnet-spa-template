import type { ComponentProps } from 'react';
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogHeader,
  DialogFooter,
  DialogTitle,
} from '~/components/ui/shadcn/dialog';

type CustomProps = {
  title: string;
  description?: string;
};
type Props = ComponentProps<typeof Dialog> & CustomProps;

export const Modal = ({
  children,
  open,
  onOpenChange,
  title,
  description,
  ...props
}: Props) => {
  return (
    <Dialog open={open} onOpenChange={onOpenChange} {...props}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>{title}</DialogTitle>
          {description && <DialogDescription>{description}</DialogDescription>}
        </DialogHeader>
        {children}
      </DialogContent>
    </Dialog>
  );
};

export const ModalFooter = ({ children }: { children: React.ReactNode }) => {
  return <DialogFooter>{children}</DialogFooter>;
};
