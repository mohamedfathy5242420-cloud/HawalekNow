// Some source names join words. Fold only for lookup so labels and IDs stay intact.
function searchKey(text: string): string {
  return text
    .normalize('NFKD')
    .toLowerCase()
    .replace(/[\p{M}\sـ-]/gu, '')
    .replace(/ى/g, 'ي')
    .replace(/ة/g, 'ه')
    .replace(/[٠-٩]/g, (digit) => String(digit.charCodeAt(0) - 0x0660));
}

export function matchesPlaceName(name: string, query: string): boolean {
  return searchKey(name).includes(searchKey(query));
}
