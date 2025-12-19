type Props = {
  errorMessages: string[];
};

export const ErrorMessages = ({ errorMessages }: Props) => {
  return (
    <div className="space-y-2">
      {errorMessages.map((errorMessage, index) => (
        <div key={index} className="text-sm font-medium text-red-500">
          {errorMessage}
        </div>
      ))}
    </div>
  );
};
