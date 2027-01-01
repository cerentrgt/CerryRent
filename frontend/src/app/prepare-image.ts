const MAX_SIZE = 1600;

// API yalnızca 3 MB'a kadar JPEG ve PNG kabul eder. Tarayıcının açabildiği her resmi (WebP, AVIF,
// büyük telefon fotoğrafı) küçültülmüş JPEG'e çevirir. Dosya resim değilse hata verir.
export async function prepareImage(file: File): Promise<File> {
  const bitmap = await createImageBitmap(file);
  const scale = Math.min(1, MAX_SIZE / Math.max(bitmap.width, bitmap.height));
  const canvas = document.createElement('canvas');
  canvas.width = Math.round(bitmap.width * scale);
  canvas.height = Math.round(bitmap.height * scale);

  const context = canvas.getContext('2d')!;
  // JPEG saydamlık tutmaz, zemin siyah çıkmasın.
  context.fillStyle = '#fff';
  context.fillRect(0, 0, canvas.width, canvas.height);
  context.drawImage(bitmap, 0, 0, canvas.width, canvas.height);
  bitmap.close();

  const blob = await new Promise<Blob | null>((resolve) => canvas.toBlob(resolve, 'image/jpeg', 0.85));
  if (!blob) throw new Error('Resim dönüştürülemedi.');
  return new File([blob], 'resim.jpg', { type: 'image/jpeg' });
}
