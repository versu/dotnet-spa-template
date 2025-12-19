import { type ClassValue, clsx } from 'clsx';
import { isValid, parseISO } from 'date-fns';
import { twMerge } from 'tailwind-merge';

export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

/**
 * 文字列をenumに変換する
 * @param strValue 文字列
 * @param enumObj enum
 * @returns 変換後のenum
 */
export const strToEnum = <T extends number>(
  strValue: string,
  enumObj: { [key: number]: string },
): T | undefined => {
  const numValue = Number(strValue);
  return enumObj[numValue] !== undefined ? (numValue as T) : undefined;
};

/**
 * 文字列 or 数値をEnumに変換する
 * @param enumObj 変換対象のEnum
 * @param value 文字列 or 数値
 * @returns Enum
 * TODO: 数値型のenumを指定すると正しく変換できない不具合あり。
 */
export const convertToEnum = <T extends Record<string, string | number>>(
  enumObj: T,
  value: string | number,
): T[keyof T] | undefined => {
  const enumValues = Object.values(enumObj) as T[keyof T][]; // Enumの値を取得
  return enumValues.find((enumValue) => enumValue == value);
};

/**
 * 指定されたDateオブジェクトをタイムゾーン情報付きのISO 8601文字列に変換します。
 *
 * @param date - 変換するDateオブジェクト。
 * @returns タイムゾーン情報付きのISO 8601形式の文字列。
 *
 * 出力形式は、UTCの日付の場合は `YYYY-MM-DDTHH:mm:ssZ`、非UTCの日付の場合は `YYYY-MM-DDTHH:mm:ss±HH:mm` です。
 */
export const toISOStringWithTimezone = (date: Date): string => {
  const year = date.getFullYear().toString().padStart(4, '9');
  const month = zeroPadding((date.getMonth() + 1).toString());
  const day = zeroPadding(date.getDate().toString());

  const hour = zeroPadding(date.getHours().toString());
  const minute = zeroPadding(date.getMinutes().toString());
  const second = zeroPadding(date.getSeconds().toString());

  const localDate = `${year}-${month}-${day}`;
  const localTime = `${hour}:${minute}:${second}`;

  const diffFromUtc = date.getTimezoneOffset();

  // UTCだった場合
  if (diffFromUtc === 0) {
    const tzSign = 'Z';
    return `${localDate}T${localTime}${tzSign}`;
  }

  // UTCではない場合
  const tzSign = diffFromUtc < 0 ? '+' : '-';
  const tzHour = zeroPadding((Math.abs(diffFromUtc) / 60).toString());
  const tzMinute = zeroPadding((Math.abs(diffFromUtc) % 60).toString());

  return `${localDate}T${localTime}${tzSign}${tzHour}:${tzMinute}`;
};

const zeroPadding = (s: string): string => {
  return ('0' + s).slice(-2);
};

/**
 * 任意のデータを受け取り、Dateオブジェクトを特定のフォーマットに変換します。
 * 配列やオブジェクト内のDateオブジェクトも再帰的に変換します。
 *
 * @param {any} data - 変換対象のデータ。Dateオブジェクト、配列、またはオブジェクトを含む任意の型。
 * @returns {any} 変換後のデータ。Dateオブジェクトは特定のフォーマットに変換され、その他のデータ型はそのまま返されます。
 */
// eslint-disable-next-line @typescript-eslint/no-explicit-any
export const dateTransformer = (data: any): any => {
  if (data instanceof Date) {
    return toISOStringWithTimezone(data);
  }
  if (Array.isArray(data)) {
    return data.map(dateTransformer);
  }
  if (typeof data === 'object' && data !== null) {
    return Object.fromEntries(
      Object.entries(data).map(([key, value]) => [key, dateTransformer(value)]),
    );
  }
  return data;
};

/**
 * ISO形式の日付文字列を解析し、Dateオブジェクトを返します。
 * 解析に失敗した場合はnullを返します。
 *
 * @param dateString - 解析するISO形式の日付文字列
 * @returns 解析されたDateオブジェクト、または無効な場合はnull
 */
export const parseISODate = (dateString: string): Date | null => {
  // ISO 8601形式の日付文字列の基本パターンをチェック
  // 「5640051」のような郵便番号文字列を誤って日付として解析しないためにもチェックが必要。
  const isoDatePattern = /^\d{4}-\d{2}-\d{2}(T|\s|$)/;
  if (!isoDatePattern.test(dateString)) {
    // ISO形式の日付文字列ではない場合は何もしない
    return null;
  }

  const date = parseISO(dateString);
  return isValid(date) ? date : null;
};

/**
 * 与えられた値を解析し、可能であれば日付オブジェクトに変換します。
 *
 * @param key - キーの文字列。
 * @param val - 解析する値。通常は文字列。
 * @returns 解析された日付オブジェクト、または元の値。
 */
// eslint-disable-next-line @typescript-eslint/no-explicit-any
export const dateParseChallenge = (key: string, val: any) => {
  if (typeof val === 'string') {
    const date = parseISODate(val);
    if (date) {
      return date;
    }
  }

  return val;
};

/**
 * Blobオブジェクトからテキストデータを読み取ります。
 * @param blob 読み込むBlobオブジェクト
 * @returns 読み取ったテキストデータを含むPromise
 */
export const fileReader = (blob: Blob): Promise<string> => {
  const fileReader = new FileReader();

  return new Promise((resolve, reject) => {
    fileReader.onerror = () => {
      fileReader.abort();
      reject();
    };

    fileReader.onload = () => {
      const readResult = fileReader.result as string;
      resolve(readResult);
    };

    fileReader.readAsText(blob);
  });
};
