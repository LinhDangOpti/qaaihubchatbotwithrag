export function buildThreshold(total: number) {
  if (total <= 0) {
    return [0];
  }

  const thresholds: number[] = [];
  for (let i = 0; i <= total; i++) {
    thresholds.push(i / total);
  }
  return thresholds;
}
