import { useCallback } from 'react';
import { useAuthLogout } from '~/api/backend/tanstack-query-client/tanstack-query-client';

export const useLogoutUsecase = () => {
  const { mutate, isPending } = useAuthLogout();

  const execute = useCallback(
    ({
      onSuccess,
      onError,
    }: {
      onSuccess?: () => void;
      onError?: () => void;
    }) => {
      mutate(undefined, {
        onSuccess: () => {
          onSuccess?.();
        },
        onError: () => {
          onError?.();
        },
      });
    },
    [mutate],
  );

  return {
    execute,
    isPending,
  };
};
