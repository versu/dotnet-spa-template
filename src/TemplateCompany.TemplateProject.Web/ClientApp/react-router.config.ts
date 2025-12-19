import type { Config } from '@react-router/dev/config';
import { validateEnv } from './env';
import { loadEnv } from 'vite';

const validatedEnv = validateEnv({
  ...loadEnv(import.meta.env.MODE, process.cwd()),
  MODE: import.meta.env.MODE,
});

export default {
  ssr: false,
  basename: validatedEnv.VITE_BASE_PATH
    ? `/${validatedEnv.VITE_BASE_PATH}`
    : '/',
} satisfies Config;
