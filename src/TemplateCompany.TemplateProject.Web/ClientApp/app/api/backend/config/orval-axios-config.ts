import type { AxiosError, AxiosRequestConfig } from 'axios';
import { axiosInstance } from './axios-config';

export const backendApiConfig = <T>(config: AxiosRequestConfig): Promise<T> => {
  const controller = new AbortController();
  const promise = axiosInstance({ ...config, signal: controller.signal }).then(
    ({ data }) => data,
  );

  // @ts-expect-error aaa
  promise.cancel = () => {
    controller.abort();
  };

  return promise;
};

// In some case with react-query and swr you want to be able to override the return error type so you can also do it here like this
export type ErrorType<Error> = AxiosError<Error>;

export type BodyType<BodyData> = BodyData;
