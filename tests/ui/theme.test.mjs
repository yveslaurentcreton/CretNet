import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import { runInNewContext } from 'node:vm';

const script = readFileSync(new URL('../../src/CretNet.Platform.Blazor.Ui/wwwroot/cn-theme.js', import.meta.url), 'utf8');

/** A browser that has stored something, and the values cn-theme.js puts on its root element. */
function browser(stored = {}) {
    const values = {};
    const attributes = {};
    const window = {};
    runInNewContext(script, {
        window,
        localStorage: { getItem: key => stored[key] ?? null, setItem: (key, value) => { stored[key] = value; } },
        document: {
            documentElement: {
                style: { setProperty: (name, value) => { values[name] = value; }, removeProperty: name => { delete values[name]; } },
                setAttribute: (name, value) => { attributes[name] = value; },
                removeAttribute: name => { delete attributes[name]; },
            },
        },
    });
    return { theme: window.cnTheme, values, attributes, stored };
}

test('the accent of the host stands until the user picks one', () => {
    assert.equal(browser().theme.load('#2b6cb0').accent, '#2b6cb0');
    assert.equal(browser({ 'cn-accent': '#7b4fb5' }).theme.load('#2b6cb0').accent, '#7b4fb5');
});

test('a look that decides the accent keeps it, whatever was stored', () => {
    const { theme, values } = browser({ 'cn-accent': '#7b4fb5' });

    assert.equal(theme.load('look').accent, 'look');
    assert.deepEqual(values, {});
});

test('with the accent of a look, day or night is stored and the accent is not', () => {
    const { theme, values, attributes, stored } = browser();

    theme.load('look');
    theme.apply('dark', 'look');

    assert.deepEqual(values, {});
    assert.equal(attributes['data-cn-theme'], 'dark');
    assert.deepEqual(stored, { 'cn-theme': 'dark' });
});
