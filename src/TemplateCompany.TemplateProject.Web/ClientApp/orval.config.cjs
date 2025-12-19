module.exports = {
  // 任意の名前を指定
  'backend-tanstack-query-client': {
    input: {
      // openapi-specのパスを指定
      target: "./openapi-spec.json",
    },
    output: {
      // クライアントの出力先を指定
      target: './app/api/backend/tanstack-query-client/tanstack-query-client.ts',
      client: 'react-query',
      // クライアントの出力モードを指定。splitを指定すると、クライアントと型定義を別ファイルに出力する
      mode: 'split',
      // orvalコマンド実行時に出力ディレクトリを削除するかどうか
      // trueにする場合は、クライアントの出力先にaxiosのカスタムインスタンㇲの設定などを配置しないこと（消してしまうので）
      clean: true,
      override: {
        useDates: true,
        useNativeEnums: true,
        // axiosのカスタムインスタンㇲを使用するように設定する
        mutator: {
          path: './app/api/backend/config/orval-axios-config.ts',
          // path で指定したファイルでexportしている名前を指定
          name: 'backendApiConfig',
        },
        // 生成したいクライアントの内容を設定する
        query: {
          useQuery: true,
          version: 5,
        },
        // /* 特定のOperationID固有の設定
        //  *   useQueryを使用するための設定
        //  *     OrvalはPOSTメソッドのAPIはDefaultでuseMutationを採用する。
        //  *     しかし、POSTメソッドをデータ取得のために使用したい場合useMutationはデータ取得のために使用するのは適切ではないため、useQueryを使用するように設定する。
        //  */
        // operations: {
        //   // 特定のoperationIdを指定
        //   Scheduler_GetScheduleList: {
        //     query: {
        //       // useQueryを使ったhookを生成する
        //       useQuery: true,
        //       version: 5,
        //     },
        //   },
        // },
      },
    },
  },
  'backend-axios-client': {
    input: {
      // openapi-specのパスを指定
      target: "./openapi-spec.json",
    },
    output: {
      // クライアントの出力先を指定
      target: './app/api/backend/api-client/api-client.ts',
      client: 'axios-functions',
      // クライアントの出力モードを指定。splitを指定すると、クライアントと型定義を別ファイルに出力する
      mode: 'split',
      // orvalコマンド実行時に出力ディレクトリを削除するかどうか
      // trueにする場合は、クライアントの出力先にaxiosのカスタムインスタンㇲの設定などを配置しないこと（消してしまうので）
      clean: true,
      override: {
        useDates: true,
        useNativeEnums: true,
        // axiosのカスタムインスタンㇲを使用するように設定する
        mutator: {
          path: './app/api/backend/config/orval-axios-config.ts',
          // path で指定したファイルでexportしている名前を指定
          name: 'backendApiConfig',
        },
      },
    },
  },
};
