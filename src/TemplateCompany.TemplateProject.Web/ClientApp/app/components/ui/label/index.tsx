import type { ComponentProps } from 'react';
import { isNullish } from 'remeda';

type CustomProps = {
  label: string;
  required?: boolean;
};
type Props = ComponentProps<'label'> & CustomProps;

export const Label = ({ label, htmlFor, required, ...rest }: Props) => {
  return (
    <>
      {isNullish(required) ? (
        <label className="text-sm font-medium text-gray-900">{label}</label>
      ) : (
        <label
          htmlFor={htmlFor}
          className={`
            mb-2 flex items-center gap-3 text-sm font-medium text-gray-900
          `}
          {...rest}
        >
          <span>{label}</span>
          {required && (
            <span className="bg-red-500 px-3 text-sm font-medium text-white">
              必須
            </span>
          )}
        </label>
      )}
    </>
  );
};
