import { toast } from 'sonner';
import { LuX } from 'react-icons/lu';

export const infoToast = (message: string) => {
  return toast.custom(
    (id) => (
      <div
        className={`
          flex w-full items-center justify-between gap-4 border-b
          border-[var(--info-border)] bg-[var(--info-bg)] px-6 py-4
          text-[var(--info-text)]
        `}
      >
        <div className="grow text-center font-semibold">{message}</div>
        <LuX
          size={24}
          className="cursor-pointer"
          onClick={() => toast.dismiss(id)}
        />
      </div>
    ),
    {
      duration: 5000,
      position: 'top-center',
      className: 'full-width-toast-with-sidebar',
    },
  );
};

export const errorToast = (message: string) => {
  return toast.custom(
    (id) => (
      <div
        className={`
          flex w-full items-center justify-between gap-4 border-b border-red-200
          bg-[rgb(240_128_130/0.9)] px-6 py-4 text-white
        `}
      >
        <div className="grow text-center font-semibold">{message}</div>
        <LuX
          size={24}
          className="cursor-pointer"
          onClick={() => toast.dismiss(id)}
        />
      </div>
    ),
    {
      duration: 5000,
      position: 'top-center',
      className: 'full-width-toast-with-sidebar',
    },
  );
};

export const successToast = (message: string) => {
  return toast.custom(
    (id) => (
      <div
        className={`
          flex w-full items-center justify-between gap-4 border-b
          border-green-200 bg-[rgb(210_237_223/0.9)] px-6 py-4 text-green-900
        `}
      >
        <div className="grow text-center font-semibold">{message}</div>
        <LuX
          size={24}
          className="cursor-pointer"
          onClick={() => toast.dismiss(id)}
        />
      </div>
    ),
    {
      duration: 5000,
      position: 'top-center',
      className: 'full-width-toast-with-sidebar',
    },
  );
};
