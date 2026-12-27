import { readFile } from 'node:fs/promises';
import assert from 'node:assert/strict';
import test from 'node:test';

const script = await readFile(new URL('../../src/CretNet.Platform.Blazor.Ui.Sample/wwwroot/static-clock.js', import.meta.url), 'utf8');
const { aim, clock, complete, cross, mask } = await import(`data:text/javascript;base64,${Buffer.from(script).toString('base64')}`);

// docs/gallery.html holds the markup of the real controls after real steps.
const gallery = await readFile(new URL('../../docs/gallery.html', import.meta.url), 'utf8');

function recorded(entry, state) {
    const section = gallery.slice(gallery.indexOf(`<section id="${entry}"`));
    const from = section.indexOf(`<template data-state="${state}"`);
    assert.notEqual(from, -1, `${entry} has no state '${state}'`);
    return tidy(section.slice(from, section.indexOf('</template>', from)));
}

const tidy = html => html.replace(/\s+/g, ' ').replace(/> </g, '><').replace(/ "/g, '"');
const clockIn = html => html.match(/<div class="cn-clock">.*?<div class="cn-clock-foot">.*?<\/button><\/div><\/div>/)[0];
const valueIn = (html, field) => html.match(new RegExp(`${field}".*?<input[^>]* value="([^"]*)"`))[1];

for (const { entry, state, time, step, action } of [
    { entry: 'cntimefield', state: 'clock', time: [9, 15], step: 0, action: 'Nu' },
    { entry: 'cntimefield', state: 'minutes', time: [9, 15], step: 1, action: 'Nu' },
    { entry: 'cntimefield', state: 'empty', time: [9, 0], step: 0, action: 'Nu' },
    { entry: 'cntimefield', state: 'seconds', time: [14, 32, 5], step: 2, action: 'Nu' },
    { entry: 'cndatetimefield', state: 'clock', time: [9, 15], step: 0, action: '◂ Datum' },
    { entry: 'cndatetimefield', state: 'seconds', time: [14, 32, 5], step: 0, action: '◂ Datum' },
]) {
    test(`draws the same clock as the real control: ${entry}, ${state}`, () => {
        assert.equal(clock(time, step, action), clockIn(recorded(entry, state)));
    });
}

test('a click on a number of the real clock picks that number', () => {
    const numbers = [['clock', 0, 24], ['minutes', 1, 12], ['seconds', 2, 12]];
    for (const [state, step, count] of numbers) {
        const marks = [...clockIn(recorded('cntimefield', state)).matchAll(/left:([\d.]+)px; top:([\d.]+)px;">(\d+)</g)];
        assert.equal(marks.length, count);
        for (const [, left, top, label] of marks) assert.equal(aim(step, left - 120, top - 120), Number(label));
    }
});

test('a point between two numbers picks the nearest minute', () => {
    const at = minute => [Math.sin(minute * Math.PI / 30) * 60, -Math.cos(minute * Math.PI / 30) * 60];
    for (let minute = 0; minute < 60; minute++) assert.equal(aim(1, ...at(minute)), minute);
    assert.equal(aim(1, ...at(59.6)), 0);
});

test('typed digits become the same time as in the real control', () => {
    const text = time => time.map(part => String(part).padStart(2, '0')).join(':');
    assert.equal(text(complete('930', 2)), valueIn(recorded('cntimefield', 'typing'), 'example-start'));
    assert.equal(text(complete('8', 2)), valueIn(recorded('cntimefield', 'partial'), 'example-start'));
    assert.equal(text(complete('2570', 2)), valueIn(recorded('cntimefield', 'impossible'), 'example-start'));
    assert.deepEqual(complete('143205', 3), [14, 32, 5]);
    assert.equal(complete('', 2), null);
    assert.equal(mask('1432', 2), '14:32');
    assert.equal(mask('930', 2), '9:30');
    assert.equal(mask('143205', 3), '14:32:05');
});

test('the cross is the one of the real control', () => {
    assert.ok(recorded('cntimefield', 'clock').includes(cross));
});
