import { useCallback } from 'react';
import { useAuthLogin } from '~/api/backend/tanstack-query-client/tanstack-query-client';
import type {
  LeefuRRV7PlaygroundWebControllersCommonError,
  LeefuRRV7PlaygroundWebControllersAuthLoginRequest,
} from '~/api/backend/tanstack-query-client/tanstack-query-client.schemas';

/**
 * ユーザー情報
 */
export type LoginResponse = {
  /** ユーザーID */
  userId: string;
  /** ユーザー名 */
  userName: string;
};

export const useLoginUsecase = () => {
  const { mutate, isPending } = useAuthLogin();

  const execute = useCallback(
    (
      request: LeefuRRV7PlaygroundWebControllersAuthLoginRequest,
      {
        onSuccess,
        onError,
      }: {
        onSuccess?: (user: LoginResponse) => void;
        onError?: (
          error: LeefuRRV7PlaygroundWebControllersCommonError[],
        ) => void;
      },
    ) => {
      mutate(
        {
          data: {
            userId: request.userId,
            password: request.password,
          },
        },
        {
          onSuccess: (response) => {
            const user: LoginResponse = {
              userId: response.userId,
              userName: response.userName,
            };
            onSuccess?.(user);
          },
          onError: (error) => {
            if (error.response) {
              onError?.(error.response.data);
            } else {
              // APIのrequestは有効だが何らかの理由でresponseが返ってこない
              // そもそもAPIをcallしようとしたがその前にエラー
              throw error;
            }
          },
        },
      );
    },
    [mutate],
  );

  return {
    execute,
    isPending,
  };
};
