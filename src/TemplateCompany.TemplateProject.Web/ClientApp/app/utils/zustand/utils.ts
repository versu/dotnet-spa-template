export type ExtractState<T> = {
  // eslint-disable-next-line @typescript-eslint/no-explicit-any
  [K in keyof T as T[K] extends (...args: any) => any ? never : K]: T[K];
};

/**
 * Formで共通で使用するSlice
 * @template TFormSchema フォームのスキーマの型
 */
export type CommonFormSlice<TFormSchema> = {
  /**
   * フォームの状態が妥当かどうか
   */
  isFormValid: () => boolean;

  /**
   * フォームの値を取得する
   * @returns フォーム
   */
  getFormValue: () => TFormSchema;

  /**
   * フォームの値をセットする
   * @param form フォームの新しい値
   */
  setFormValue: (form: TFormSchema) => void;

  /**
   * フォームの値をリセットする
   */
  resetFormValue: () => void;
};
