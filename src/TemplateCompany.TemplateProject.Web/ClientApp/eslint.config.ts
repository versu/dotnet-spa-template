import eslint from '@eslint/js';
import globals from 'globals';
import * as tsEslint from 'typescript-eslint';
import pluginReact from 'eslint-plugin-react';
import * as pluginReactHooks from 'eslint-plugin-react-hooks';
import eslintParserTypeScript from '@typescript-eslint/parser';
import eslintPluginBetterTailwindcss from 'eslint-plugin-better-tailwindcss';
import { defineConfig, globalIgnores } from 'eslint/config';
import pluginImport from 'eslint-plugin-import';
import pluginJsxAlly from 'eslint-plugin-jsx-a11y';
import pluginPrettier from 'eslint-config-prettier/flat';

const configs = [
  // Exclude files and directories that should not be targeted by eslint
  globalIgnores(['**/node_modules', '**/build', '**/.react-router']),
  {
    files: ['**/*.{ts,tsx,cts,mts}'],
    languageOptions: {
      parser: eslintParserTypeScript,
      parserOptions: {
        project: true,
      },
    },
  },
  // settings for all configObjects
  {
    settings: {
      react: {
        version: 'detect',
      },
      formComponents: ['Form'],
      linkComponents: [
        { name: 'Link', linkAttribute: 'to' },
        { name: 'NavLink', linkAttribute: 'to' },
      ],
      'import/resolver': {
        typescript: {},
      },
    },
  },
  // eslint
  {
    ...eslint.configs.recommended,
    languageOptions: {
      // ecmaVersion: 'latest',
      // sourceType: "modules",
      globals: {
        ...globals.browser,
        ...globals.commonjs,
        ...globals.es2015,
      },
      parserOptions: {
        ecmaFeatures: {
          jsx: true,
        },
      },
    },
  },
  // eslint-plugin-better-tailwindcss
  {
    files: ['**/*.{jsx,tsx}'],
    plugins: { 'better-tailwindcss': eslintPluginBetterTailwindcss },
    rules: {
      ...eslintPluginBetterTailwindcss.configs['recommended-error'].rules,
      'better-tailwindcss/enforce-consistent-line-wrapping': [
        'error',
        {
          lineBreakStyle: 'windows',
        },
      ],
      'better-tailwindcss/no-unregistered-classes': [
        'error',
        {
          // tailwindcss で定義したカスタムクラスを認識させるための設定
          detectComponentClasses: true,
        },
      ],
    },
    settings: {
      'better-tailwindcss': {
        // tailwindcss 4: the path to the entry file of the css based tailwind config (eg: `src/global.css`)
        entryPoint: 'app/app.css',
      },
    },
  },
  // eslint-plugin-react
  {
    ...pluginReact.configs.flat.recommended,
    rules: {
      ...pluginReact.configs.recommended.rules,
      ...pluginReact.configs.flat['jsx-runtime'].rules,
    },
  },
  // eslint-plugin-react-hooks
  pluginReactHooks.configs['recommended-latest'],
  // typescript-eslint
  tsEslint.configs.recommended,
  {
    rules: {
      '@typescript-eslint/consistent-type-imports': 'error',
      // 厳格すぎるチェックはOFFにする
      'react/prop-types': 'off',
    },
  },
  // eslint-plugin-import
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      pluginImport.flatConfigs.recommended,
      pluginImport.flatConfigs.typescript,
    ],
  },
  // eslint-plugin-jsx-a11y
  pluginJsxAlly.flatConfigs.recommended,
  // eslint-config-prettier
  pluginPrettier,
];

// @ts-expect-error コンパイルエラーが発生しているが、設定自体は正常動作しているため一旦無視する（型定義側の対応待ち）
export default defineConfig([...configs]);
