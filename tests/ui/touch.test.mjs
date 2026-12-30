import { readFile } from 'node:fs/promises';
import assert from 'node:assert/strict';
import test from 'node:test';

const source = await readFile(new URL('../../src/CretNet.Platform.Blazor.Ui/wwwroot/cn-touch.js', import.meta.url), 'utf8');

/** As much of a page as the script needs: elements that know their parents, and the events of a finger. */
class Element {
    constructor(name, parent, height = 400) {
        Object.assign(this, { name, parentElement: parent, offsetHeight: height, style: {}, children: [], clicks: 0 });
        parent?.children.push(this);
        const names = new Set(name.split('.').filter(Boolean));
        this.classList = {
            add: (one) => names.add(one), remove: (one) => names.delete(one), contains: (one) => names.has(one),
            toggle: (one, on) => (on ? names.add(one) : names.delete(one)),
        };
    }

    is(selector) { return selector.split(',').some((one) => one.trim().replace(':scope > ', '').split('.').filter(Boolean).every((name) => this.classList.contains(name)) && one.includes('.')); }
    closest(selector) { return this.is(selector) ? this : this.parentElement?.closest(selector) ?? null; }
    querySelector(selector) {
        const side = /data-cn-swipe="(\w+)"/.exec(selector)?.[1];
        const fits = (child) => (side ? child.side === side : child.is(selector));
        return this.children.find(fits) ?? this.children.map((child) => child.querySelector(selector)).find(Boolean) ?? null;
    }

    click() { this.clicks++; }
}

let phone = true;
const listeners = {};
const page = {};
const view = { height: 800, offsetTop: 0, listeners: {}, addEventListener(type, handler) { this.listeners[type] = handler; } };
Object.assign(globalThis, {
    Element,
    innerHeight: 800,
    window: { visualViewport: view },
    document: { documentElement: { style: { setProperty: (name, value) => { page[name] = value; } } } },
    matchMedia: () => ({ get matches() { return phone; } }),
    addEventListener: (type, handler) => (listeners[type] ??= []).push(handler),
    removeEventListener: (type, handler) => { listeners[type] = listeners[type].filter((one) => one !== handler); },
});
await import(`data:text/javascript;base64,${Buffer.from(source).toString('base64')}`);

const fire = (type, more) => [...(listeners[type] ?? [])].forEach((handler) => handler({ type, pointerId: 1, isPrimary: true, pointerType: 'touch', timeStamp: 0, ...more }));
/** A finger that goes over the points in the given time, and lets go. */
function finger(target, points, { milliseconds = 600, end = 'pointerup', pointerType = 'touch' } = {}) {
    const [[x, y], ...rest] = points;
    fire('pointerdown', { target, clientX: x, clientY: y, pointerType });
    rest.forEach(([a, b]) => fire('pointermove', { target, clientX: a, clientY: b, pointerType }));
    fire(end, { target, clientX: rest.at(-1)[0], clientY: rest.at(-1)[1], timeStamp: milliseconds, pointerType });
}
const settled = () => new Promise((done) => setTimeout(done, 320));

function sheet() {
    const dialog = new Element('.cn-dialog'), title = new Element('.cn-dialog-header', dialog), close = new Element('.cn-dialog-close', title);
    return { dialog, title, close };
}
function row(sides = ['right'], kind = '.cn-swipe.cn-swipe--row') {
    const swipe = new Element(kind), front = new Element('.cn-swipe-front', swipe), text = new Element('.text', front);
    const buttons = Object.fromEntries(sides.map((side) => { const button = new Element('.button', swipe); button.side = side; return [side, button]; }));
    return { swipe, front, text, buttons };
}

test('a window follows the finger, and closes when it is pulled far enough', async () => {
    const far = sheet();
    finger(far.title, [[200, 500], [200, 560], [202, 640]]);
    assert.equal(far.dialog.style.transform, 'translateY(105%)');
    await settled();
    assert.equal(far.close.clicks, 1);

    const near = sheet();
    finger(near.title, [[200, 500], [200, 560]]);
    assert.equal(near.dialog.style.transform, '', 'it goes back');
    await settled();
    assert.equal(near.close.clicks, 0);
});

test('a short, quick pull closes it too; up, a cancelled touch and a wider screen do not', async () => {
    const quick = sheet();
    finger(quick.title, [[200, 500], [200, 560]], { milliseconds: 70 });
    const up = sheet();
    finger(up.title, [[200, 500], [200, 300]], { milliseconds: 70 });
    const cancelled = sheet();
    finger(cancelled.title, [[200, 500], [200, 700]], { end: 'pointercancel' });
    phone = false;
    const wide = sheet();
    finger(wide.title, [[200, 500], [200, 700]]);
    phone = true;
    await settled();
    assert.deepEqual([quick, up, cancelled, wide].map(({ close }) => close.clicks), [1, 0, 0, 0]);
    assert.equal(wide.dialog.style.transform, undefined);
});

test('a row goes along to the side that does something, and does it when it went far enough', async () => {
    const { swipe, front, text, buttons } = row();
    fire('pointerdown', { target: text, clientX: 50, clientY: 100 });
    fire('pointermove', { target: text, clientX: 110, clientY: 104 });
    assert.equal(front.style.transform, 'translateX(60px)');
    assert.ok(swipe.classList.contains('is-moving') && !swipe.classList.contains('is-far'));
    fire('pointermove', { target: text, clientX: 150, clientY: 104 });
    assert.ok(swipe.classList.contains('is-far'));
    fire('pointerup', { target: text, clientX: 150, clientY: 104 });
    assert.equal(front.style.transform, '');
    await settled();
    assert.equal(buttons.right.clicks, 1);
    assert.ok(!swipe.classList.contains('is-moving'));
});

test('too short, to the other side, up and down or with a mouse, a row does nothing', async () => {
    const rows = Array.from({ length: 4 }, () => row());
    finger(rows[0].text, [[50, 100], [100, 100]]);
    finger(rows[1].text, [[250, 100], [90, 100]]);
    finger(rows[2].text, [[50, 100], [54, 130], [200, 140]]);
    finger(rows[3].text, [[50, 100], [200, 100]], { pointerType: 'mouse' });
    await settled();
    assert.deepEqual(rows.map(({ buttons }) => buttons.right.clicks), [0, 0, 0, 0]);
    assert.equal(rows[1].front.style.transform, undefined, 'nothing moves to a side without an action');
});

test('the click of the same finger does not open what lies under it', async () => {
    const { text } = row();
    finger(text, [[50, 100], [200, 100]]);
    let stopped = 0;
    fire('click', { stopPropagation: () => stopped++, preventDefault: () => stopped++ });
    assert.equal(stopped, 2);
    await settled();
    assert.equal(listeners.click?.length ?? 0, 0, 'the next click is an ordinary one');
});

test('a page goes both ways, and asks for less than a row', async () => {
    const day = row(['left', 'right'], '.cn-swipe');
    finger(day.text, [[250, 100], [180, 100]]);
    await settled();
    finger(day.text, [[100, 100], [170, 100]]);
    await settled();
    assert.deepEqual([day.buttons.left.clicks, day.buttons.right.clicks], [1, 1]);
});

test('the page knows how much of it the keyboard covers', () => {
    assert.deepEqual([page['--cn-keyboard'], page['--cn-in-sight']], ['0px', '800px']);
    Object.assign(view, { height: 460, offsetTop: 40 });
    view.listeners.resize();
    assert.deepEqual([page['--cn-keyboard'], page['--cn-in-sight']], ['300px', '460px']);
});
