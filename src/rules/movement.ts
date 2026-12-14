export function rollSixSidedDie(random: () => number): number {
  return Math.floor(random() * 6) + 1;
}

export function advance(position: number, steps: number, finish: number): number {
  return Math.min(position + steps, finish);
}
