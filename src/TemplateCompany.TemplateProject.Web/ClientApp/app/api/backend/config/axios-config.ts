import type { AxiosRequestTransformer } from 'axios';
import axios from 'axios';
import { getEnv } from 'env';
import { dateParseChallenge, dateTransformer, fileReader } from '~/utils/utils';

const validatedEnv = getEnv();

export const axiosInstance = axios.create({
  baseURL: validatedEnv.VITE_WEB_API_BASE_URL,
  // withCredentials: validatedEnv.MODE === 'development', // 開発環境ではクロスドメインでのCookie送受信を可能にする
  withCredentials: true,
  // eslint-disable-next-line @typescript-eslint/no-explicit-any
  transformResponse: (data: any) => {
    if (typeof data === 'string') {
      try {
        return JSON.parse(data, dateParseChallenge);
        // eslint-disable-next-line @typescript-eslint/no-unused-vars
      } catch (e) {
        // Ignore error
      }
    }
    return data;
  },
  transformRequest: [
    dateTransformer,
    ...(axios.defaults.transformRequest as AxiosRequestTransformer[]),
  ],
});

axiosInstance.interceptors.response.use(
  (response) => response,
  async (error) => {
    // axios は成功時のレスポンス型がBlobの場合、エラー時のレスポンスがjsonであってもレスポンスがBlobとなってしまう。
    // そのため、エラー時にBlobで受け取ったエラーをJSONに変換する
    if (
      error.request.responseType === 'blob' &&
      error.response?.data instanceof Blob
    ) {
      try {
        const text = await fileReader(error.response.data);
        const jsonData = JSON.parse(text);
        error.response.data = jsonData;
      } catch (e) {
        console.error('Failed to parse blob error response:', e);
      }
      return Promise.reject(error);
    }

    // それ以外は何もしない
    return Promise.reject(error);
  },
);
