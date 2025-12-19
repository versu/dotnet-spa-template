import { useState } from 'react';

/**
 * blur したフィールドではバリデーションエラーを表示する制御を提供するフック
 * @returns
 */
export const useFieldUiState = () => {
  const [isFocused, setIsFocused] = useState(false);

  return {
    canShowError: isFocused,
    onBlur: () => setIsFocused(true),
  };
};
