import assert from 'node:assert/strict';
import ar from '../src/app/core/ar.json' with { type: 'json' };
import en from '../src/app/core/en.json' with { type: 'json' };
const keys = Object.keys(ar).sort();
assert.deepEqual(keys, Object.keys(en).sort());
for (const key of keys) {
  assert.ok(ar[key].trim() && en[key].trim(), key);
  assert.deepEqual(ar[key].match(/\{\d+\}/g), en[key].match(/\{\d+\}/g), key);
}
console.log(keys.length + ' matching translation keys');
