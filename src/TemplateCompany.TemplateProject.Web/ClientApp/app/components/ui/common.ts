/**
 * フォームの項目に共通のProps
 */
export type FormItemProps = {
  /**
   * ラベル
   */
  label?: string;

  /**
   * 必須かどうか
   */
  required?: boolean;

  /**
   * エラーメッセージ
   */
  errorMessages?: string[];
};
