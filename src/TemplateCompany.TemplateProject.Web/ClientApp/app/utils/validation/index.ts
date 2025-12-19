/**
 * 検証結果
 * @template T 検証対象の値の型
 */
export type ValidationResult<T> = {
  /**
   * 検証対象の値
   */
  input: T;

  /**
   * 検証結果
   */
  isOk: boolean;

  /**
   * エラーメッセージ
   */
  errorMessage: string;
};

/**
 * 検証関数
 * @param input 検証対象の値
 * @template T 検証対象の値の型
 * @returns 検証結果
 */
export type Validator<T> = (input: T) => ValidationResult<T>;

/**
 * 検証結果のリストからエラーメッセージのリストを取得する
 * @param validationResults 検証結果のリスト
 * @returns エラーメッセージのリスト
 */
export const getErrorMessagesFrom = (
  validationResults: ValidationResult<unknown>[]
): string[] => {
  return validationResults
    .filter((validationResult) => !validationResult.isOk)
    .map((validationResult) => validationResult.errorMessage);
};
