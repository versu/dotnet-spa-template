import { z } from 'zod';

/**
 * 環境変数のスキーマを定義します
 * - VITE_WEB_API_BASE_URL: APIのベースURLを表します
 * - VITE_BASE_PATH: アプリケーションのベースパスを表します
 */
const envSchema = z.object({
  /** APIサーバーのベースURL */
  VITE_WEB_API_BASE_URL: z.string().default(''),
  /** アプリケーションのベースパス */
  VITE_BASE_PATH: z.string().default(''),
  MODE: z.string(),
});

/**
 * 任意の環境オブジェクトをスキーマで検証して返します
 * この関数は、アプリ起動時に`vite-config.ts`や`react-router.config.ts`で loadEnv と組み合わせて検証された環境変数を取得するために使用します。
 * アプリケーションコード内で環境変数を取得する場合は、`getEnv`関数を使用してください。
 * @param env 検証対象の環境オブジェクト
 * @returns 検証済みの環境オブジェクト
 */
export const validateEnv = envSchema.parse;

/**
 * import.meta.env をスキーマ検証して返します
 * この関数は、アプリケーション起動時に`vite-config.ts`や`react-router.config.ts`では使用できません
 * （アプリ起動時に環境変数にアクセスするためには、loadEnv 関数でのアクセスが必要なため、import.meta.env に直接アクセスすると値がundefinedになってしまうため）
 * @returns 検証済みの環境オブジェクト
 */
export const getEnv = () => {
  return envSchema.parse(import.meta.env);
};
