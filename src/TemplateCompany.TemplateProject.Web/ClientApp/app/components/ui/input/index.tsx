import type { ComponentProps } from 'react';
import { Input as InputPrimitive } from '~/components/ui/shadcn/input';
import { Label } from '../label';
import { isNullish } from 'remeda';
import { ErrorMessages } from '../error-messages';
import type { FormItemProps } from '../common';

// type CustomProps = {
//   setValue?: (value: string) => void;
// };
// type Props = ComponentProps<'input'> & FormItemProps & CustomProps;

type Props = ComponentProps<'input'> & FormItemProps;

export const Input = ({
  label,
  required = false,
  errorMessages,
  // setValue,
  ...rest
}: Props) => {
  // const hundleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
  //   setValue?.(e.target.value);
  // };
  return (
    <>
      <div>
        {!isNullish(label) && <Label label={label} required={required} />}
        {/* <InputPrimitive onChange={hundleChange} {...rest} /> */}
        <InputPrimitive {...rest} />
        {!isNullish(errorMessages) && (
          <ErrorMessages errorMessages={errorMessages} />
        )}
      </div>
    </>
  );
};
