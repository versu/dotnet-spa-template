type SpacerProps = {
  size: number;
  horizontal?: boolean;
};

export const Spacer = ({ size, horizontal }: SpacerProps) => {
  return (
    <div
      style={
        horizontal
          ? {
              width: size,
              height: 'auto',
              display: 'inline-block',
              flexShrink: 0,
            }
          : { width: 'auto', height: size, flexShrink: 0 }
      }
    />
  );
};
