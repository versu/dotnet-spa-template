import type { ComponentProps } from 'react';
import { Button as ButtonPrimitive } from '~/components/ui/shadcn/button';

type Props = ComponentProps<typeof ButtonPrimitive>;

export const Button = ({ ...props }: Props) => {
  return <ButtonPrimitive {...props} />;
};
