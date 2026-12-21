import spacedNames from './place-spacing.ar.json';

// Arabic place names from Open Admin Data (CC BY 4.0). See VERSIONS.md.
// Match whole joined tokens only. Never guess where a new name should split.
const spacing = new Map(spacedNames.map((label) => [label.replaceAll(' ', ''), label]));

export function arabicPlaceLabel(name: string): string {
  return name
    .trim()
    .split(/\s+/)
    .map((word) => spacing.get(word) ?? word)
    .join(' ');
}
