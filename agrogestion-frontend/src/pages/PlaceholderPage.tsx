type Props = {
  title: string;
};

export default function PlaceholderPage({ title }: Props) {
  return (
    <div className="placeholder-page">
      <h2>{title}</h2>
      <p>Esta pantalla será implementada en el siguiente paso.</p>
    </div>
  );
}