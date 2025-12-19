import { isEmpty } from 'remeda';
import type { Validator } from '..';
import { is, pipe, string, maxLength } from 'valibot';

/**
 * 空文字かどうかを検証する（空文字でなければOK）
 * @param value 検証対象の文字列
 * @returns 検証結果
 */
export const notEmptyInputValidation: Validator<string> = (value: string) => {
  return {
    input: value,
    isOk: !isEmpty(value),
    errorMessage: '1文字以上入力してください',
  };
};

/**
 * 文字数が最大文字数を超えていないか検証する（文字数がn文字以下であればOK）
 * @param max 最大文字数
 * @param value 検証対象の文字列
 * @returns 検証結果
 */
export const maxLengthInputValidation =
  (max: number): Validator<string> =>
  (value) => {
    return {
      input: value,
      isOk: is(pipe(string(), maxLength(max)), value),
      errorMessage: `${max}文字以下で入力してください`,
    };
  };

/**
 * 数値のみで構成されているか検証する
 * @param value 検証対象の文字列
 * @returns 検証結果
 */
export const numericOnlyValidation: Validator<string> = (value: string) => {
  return {
    input: value,
    isOk: /^\d*$/.test(value),
    errorMessage: '数値のみで入力してください',
  };
};

/**
 * 文字数が指定された桁数と一致するか検証する
 * @param length 指定桁数
 * @param value 検証対象の文字列
 * @returns 検証結果
 */
export const exactLengthValidation =
  (length: number): Validator<string> =>
  (value) => {
    return {
      input: value,
      isOk: value.length === length,
      errorMessage: `${length}桁で入力してください`,
    };
  };

/**
 * バイト数が指定された最大バイト数以下か検証する
 * @param max 最大バイト数
 * @param value 検証対象の文字列
 * @returns 検証結果
 */
export const maxByteLengthValidation =
  (max: number): Validator<string> =>
  (value) => {
    const byteLength = new TextEncoder().encode(value).length;
    return {
      input: value,
      isOk: byteLength <= max,
      errorMessage: `${max}バイト以下で入力してください（現在: ${byteLength}バイト）`,
    };
  };
