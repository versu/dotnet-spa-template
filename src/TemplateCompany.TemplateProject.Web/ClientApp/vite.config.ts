import { reactRouter } from '@react-router/dev/vite';
import tailwindcss from '@tailwindcss/vite';
import { defineConfig, loadEnv } from 'vite';
import tsconfigPaths from 'vite-tsconfig-paths';
import { validateEnv } from './env';

export default defineConfig(({ mode, command }) => {
  const validatedEnv = validateEnv({
    ...loadEnv(mode, process.cwd()),
    MODE: mode,
  });
  let basePath = '/';
  if (validatedEnv.VITE_BASE_PATH) {
    if (command === 'serve') {
      basePath = `/${validatedEnv.VITE_BASE_PATH}`;
    } else {
      basePath = `/${validatedEnv.VITE_BASE_PATH}/`;
    }
  }
  return {
    base: basePath,
    plugins: [tailwindcss(), reactRouter(), tsconfigPaths()],
  };
});
