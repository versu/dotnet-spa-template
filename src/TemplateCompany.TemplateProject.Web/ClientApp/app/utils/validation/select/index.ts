import type { Validator } from '..';

/**
 * nullでなければOK
 */
export const notEmptySelectValidation: Validator<string | null> = (value) => {
  return {
    input: value,
    isOk: !!value,
    errorMessage: '選択してください',
  };
};
