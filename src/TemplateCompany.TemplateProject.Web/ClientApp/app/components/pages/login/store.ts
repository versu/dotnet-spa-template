import { createSelector } from 'reselect';
import type { StateCreator } from 'zustand';
import { create } from 'zustand';
import { devtools } from 'zustand/middleware';
import type { LeefuRRV7PlaygroundWebControllersCommonError } from '~/api/backend/tanstack-query-client/tanstack-query-client.schemas';
import { getErrorMessagesFrom } from '~/utils/validation';
import { notEmptyInputValidation } from '~/utils/validation/input';
import type { CommonFormSlice, ExtractState } from '~/utils/zustand/utils';

//==============================================================================================
// Sliceの作成
//==============================================================================================

/**
 * ログインフォームSliceの型定義
 */
/**
 * ログインフォームSliceの型定義
 */
export type LoginFormSlice = {
  /** ユーザー名 */
  userName: string;
  /**
   * ユーザー名を設定します
   * @param userName 設定するユーザー名
   * @returns なし
   */
  setUserName: (userName: string) => void;
  /** パスワード */
  password: string;
  /**
   * パスワードを設定します
   * @param password 設定するパスワード
   * @returns なし
   */
  setPassword: (password: string) => void;
  /**
   * ログイン実行時に発生するサーバーエラー
   */
  loginServerError?: LeefuRRV7PlaygroundWebControllersCommonError[];
  /**
   * ログイン実行時に発生するサーバーエラーを設定します
   * @param error サーバーエラー（未設定の場合はundefined）
   * @returns なし
   */
  setLoginServerError: (
    error?: LeefuRRV7PlaygroundWebControllersCommonError[],
  ) => void;
};

/**
 * Formの型（storeから状態のみを抽出（関数以外のプロパティを抽出））
 */
type LoginForm = ExtractState<LoginFormSlice>;

//==============================================================================================
// Storeの定義
//==============================================================================================

/**
 * ログインフォームStoreの型定義
 */
export type LoginFormStore = CommonFormSlice<LoginForm> & LoginFormSlice;

/**
 * ログインフォームSliceの作成
 */
const createLoginFormSlice =
  (initialState: LoginForm): StateCreator<LoginFormStore> =>
  (set, get) => ({
    userName: initialState.userName,
    setUserName: (userName) => set({ userName }),
    password: initialState.password,
    setPassword: (password) => set({ password }),
    loginServerError: initialState.loginServerError,
    setLoginServerError: (error) => set({ loginServerError: error }),

    // CommonFormSliceの実装
    getFormValue: get,
    setFormValue: (form) => set(form),
    isFormValid: () => {
      const state = get();
      return (
        getPasswordErrorMessages(state).length === 0 &&
        getUserNameErrorMessages(state).length === 0
      );
    },
    resetFormValue: () => set(initialState),
  });

//==============================================================================================
// Selectorの定義
//==============================================================================================

/**
 * ユーザー名のバリデーションエラーメッセージを取得する
 * @param state LoginFormStoreの状態
 * @returns ユーザー名のバリデーションエラーメッセージ配列
 */
export const getUserNameErrorMessages = createSelector(
  [(state: LoginFormStore) => state.userName],
  (userName: string) => {
    const validationResults = [notEmptyInputValidation(userName)];
    return getErrorMessagesFrom(validationResults);
  },
);

/**
 * パスワードのバリデーションエラーメッセージを取得する
 * @param state LoginFormStoreの状態
 * @returns パスワードのバリデーションエラーメッセージ配列
 */
export const getPasswordErrorMessages = createSelector(
  [(state: LoginFormStore) => state.password],
  (password: string) => {
    const validationResults = [notEmptyInputValidation(password)];
    return getErrorMessagesFrom(validationResults);
  },
);

/**
 * ログインフォームに関するサーバーエラーメッセージを取得する
 * @param state Storeの状態
 * @returns ログインフォームエラーメッセージ
 */
export const getLoginFormServerErrorMessages = createSelector(
  (state: LoginFormStore) => state.loginServerError,
  (error) => {
    if (!error) return [];

    return error.map((e) => e.message ?? '');
  },
);

//==============================================================================================
// Storeを作成
//==============================================================================================

/**
 * 初期状態
 */
const initialState: LoginForm = {
  userName: '',
  password: '',
  loginServerError: undefined,
};

/**
 * ログインフォームStore
 */
export const useLoginFormStore = create<LoginFormStore>()(
  devtools<LoginFormStore>(createLoginFormSlice(initialState), {
    name: 'LoginFormStore',
  }),
);
