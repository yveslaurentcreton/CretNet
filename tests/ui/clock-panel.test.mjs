import { readFile } from 'node:fs/promises';
import assert from 'node:assert/strict';
import test from 'node:test';

const source = await readFile(new URL('../../src/CretNet.Platform.Blazor.Ui/Components/CnClockPanel.razor.js', import.meta.url), 'utf8');
const { grab } = await import(`data:text/javascript;base64,${Buffer.from(source).toString('base64')}`);

const dial = setPointerCapture => ({
    isConnected: true,
    setPointerCapture,
    getBoundingClientRect: () => ({ left: 100, top: 40, width: 240, height: 240 }),
});

test('a press on the dial keeps the pointer and tells where the centre is', () => {
    const kept = [];
    assert.deepEqual(grab(dial(pointer => kept.push(pointer)), 7), [220, 160]);
    assert.deepEqual(kept, [7]);
});

test('a pointer that is already released still gets the centre', () => {
    assert.deepEqual(grab(dial(() => { throw new DOMException('gone', 'NotFoundError'); }), 7), [220, 160]);
});

test('a clock that is already closed has no centre', () => {
    assert.deepEqual(grab(null, 7), []);
    assert.deepEqual(grab({ isConnected: false }, 7), []);
});
