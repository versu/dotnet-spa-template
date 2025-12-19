import { AlertCircle } from 'lucide-react';
import { Alert, AlertDescription, AlertTitle } from '../shadcn/alert';

type Props = {
  serverErrorMessages: string[];
};

export const ServerErrorMessages = ({ serverErrorMessages }: Props) => {
  return (
    <Alert variant="destructive">
      <AlertCircle className="h-4 w-4" />
      <AlertTitle>
        入力内容に問題があります。入力内容を修正してください。
      </AlertTitle>
      <AlertDescription>
        <ul className="list-inside list-disc text-sm">
          {serverErrorMessages.map((msg, index) => (
            <li key={index}>{msg}</li>
          ))}
        </ul>
      </AlertDescription>
    </Alert>
  );
};
