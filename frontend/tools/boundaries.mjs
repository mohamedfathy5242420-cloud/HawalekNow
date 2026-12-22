import { readdirSync, readFileSync } from 'node:fs';
import { relative, resolve, dirname, sep } from 'node:path';
import ts from 'typescript';
const root = resolve('src/app');
for (const file of readdirSync(root, { recursive: true })) {
  if (!file.endsWith('.ts') || file.endsWith('.spec.ts')) continue;
  const [area, feature] = file.split(sep);
  const path = resolve(root, file);
  for (const ref of ts.preProcessFile(readFileSync(path, 'utf8'), true, true).importedFiles) {
    if (!ref.fileName.startsWith('.')) continue;
    const [target, name] = relative(root, resolve(dirname(path), ref.fileName)).split(sep);
    if (
      (area === 'core' && target !== 'core') ||
      (area === 'shared' && !['core', 'shared'].includes(target)) ||
      (area === 'features' && target === 'features' && name !== feature)
    ) {
      throw new Error(file + ' cannot depend on ' + ref.fileName);
    }
  }
}
console.log('Feature boundaries OK');
