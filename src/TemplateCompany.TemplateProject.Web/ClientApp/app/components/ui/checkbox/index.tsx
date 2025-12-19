import type { ComponentProps } from 'react';
import type { FormItemProps } from '../common';
import { Checkbox as CheckboxPrimitive } from '~/components/ui/shadcn/checkbox';
import { isNullish } from 'remeda';

type CustomProps = {
  onValueChange?: (value: boolean) => void;
};
type Prop = FormItemProps &
  ComponentProps<typeof CheckboxPrimitive> &
  CustomProps;

export const Checkbox = ({ label, onValueChange, ...rest }: Prop) => {
  return (
    <>
      {isNullish(label) ? (
        <CheckboxPrimitive onCheckedChange={onValueChange} {...rest} />
      ) : (
        <label
          className={`flex items-center gap-2 text-sm font-medium text-gray-900`}
        >
          <CheckboxPrimitive onCheckedChange={onValueChange} {...rest} />
          {label}
        </label>
      )}
    </>
  );
};
