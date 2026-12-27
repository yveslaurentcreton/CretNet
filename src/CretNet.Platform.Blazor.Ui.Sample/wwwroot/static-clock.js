// The clock of a time field in a page without Blazor: the gallery and the control
// catalogue as files, and a design mock made from them. The real control is
// CnTimeField with CnClockPanel; tests/ui/static-clock.test.mjs holds this copy
// against the markup of the real one.

const RADIUS = 120, OUTER = 96, INNER = 62;
const HINTS = ['Kies het uur', 'Kies de minuten', 'Kies de seconden'];

const two = number => String(number).padStart(2, '0');
const text = time => time.map(two).join(':');
const nine = count => [9, 0, 0].slice(0, count);

// Where a value stands on the face: the degrees from twelve o'clock and the radius of its ring.
const place = (step, value) =>
    step > 0 ? [value * 6, OUTER] : [value % 12 * 30, value >= 1 && value <= 12 ? OUTER : INNER];

/** The value under a point of the face, with the point counted from the centre. */
export function aim(step, x, y) {
    const angle = (Math.atan2(y, x) * 180 / Math.PI + 450) % 360;
    if (step > 0) return Math.round(angle / 6) % 60;

    const hour = Math.round(angle / 30) % 12;
    const isInner = Math.hypot(x, y) < (OUTER + INNER) / 2;
    return isInner ? hour && hour + 12 : hour || 12;
}

const head = (time, step) => time
    .map((part, index) => `<button type="button" class="cn-clock-part${index === step ? ' cn-clock-part--active' : ''}">${two(part)}</button>`)
    .join('<span class="cn-clock-colon">:</span>');

function face(time, step) {
    const twelve = Array.from({ length: 12 }, (_, index) => index);
    const values = step > 0 ? twelve.map(index => index * 5) : [...twelve.map(index => index || 12), ...twelve.map(index => index && index + 12)];
    const numbers = values.map(value => {
        const [angle, ring] = place(step, value);
        const radians = (angle - 90) * Math.PI / 180;
        const at = share => Number((RADIUS + share * ring).toFixed(2));
        const kind = (ring === INNER ? ' cn-clock-num--inner' : '') + (value === time[step] ? ' cn-clock-num--sel' : '');
        const label = step > 0 || ring === INNER ? two(value) : value;
        return `<span class="cn-clock-num${kind}" style="left:${at(Math.cos(radians))}px; top:${at(Math.sin(radians))}px;">${label}</span>`;
    });
    const [angle, ring] = place(step, time[step]);
    return `<span class="cn-clock-hand" style="width:${ring}px; transform: rotate(${angle - 90}deg);"></span><span class="cn-clock-centre"></span>${numbers.join('')}`;
}

/** The markup of the clock. The time is a list: hour, minutes and, when the field asks for them, seconds. */
export const clock = (time, step, action) =>
    `<div class="cn-clock"><div class="cn-clock-head">${head(time, step)}</div><div class="cn-clock-dial">${face(time, step)}</div>`
    + `<div class="cn-clock-foot"><span class="cn-cal-hint">${HINTS[step]}</span><span class="cn-cal-foot-spacer"></span>`
    + `<button type="button" class="cn-cal-action">${action}</button></div></div>`;

/** The cross that empties the field. */
export const cross = '<button type="button" class="cn-date-clear" title="Wissen" aria-label="Wissen">'
    + '<svg class="cn-icon" data-icon-role="action" viewBox="0 0 16 16" aria-hidden="true" focusable="false">'
    + '<path d="M4 4l8 8M12 4l-8 8" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round"></path></svg></button>';

// Hour, minutes and seconds as far as they are typed. No hour starts with a 3, so 930 is half past nine.
function split(typed, count) {
    const digits = typed.replace(/\D/g, '');
    const hour = digits[0] > '2' ? 1 : 2;
    return [digits.slice(0, hour), digits.slice(hour, hour + 2), digits.slice(hour + 2, hour + 4)].slice(0, count).filter(Boolean);
}

/** The typed digits with the separators between them. */
export const mask = (typed, count) => split(typed, count).join(':');

/** What Enter makes of the typed digits: the rest is zero, and a time that does not exist becomes the nearest that does. */
export function complete(digits, count) {
    const typed = split(digits, count);
    if (!typed.length) return null;

    const [hour, ...rest] = Array.from({ length: count }, (_, index) => Number(typed[index] ?? 0));
    return [Math.min(hour, 23), ...rest.map(part => Math.min(part, 59))];
}

const isTime = element => element.matches?.('.cn-time-input, .cn-time-input--seconds');
const inputOf = field => field.querySelector('.cn-time-input, .cn-time-input--seconds');
const countOf = input => input.matches('.cn-time-input--seconds') ? 3 : 2;
// A field with a date in front of the time brings its own calendar, cross and way back.
const hasDate = field => field.querySelectorAll('.cn-date-input').length > 1;
const isFixed = input => input.readOnly || input.disabled;

let isMovingFocus = false;
// What the field said when its clock opened, for Escape.
const before = new WeakMap();

function open(input) {
    const field = input.closest('.cn-date');
    if (isFixed(input) || field.querySelector('.cn-clock')) return;

    before.set(input, input.value);
    const panel = document.createElement('div');
    panel.className = 'cn-date-pop';
    panel.setAttribute('role', 'dialog');
    panel.setAttribute('aria-label', input.getAttribute('aria-label') ?? '');
    panel.innerHTML = clock(complete(input.value, countOf(input)) ?? nine(countOf(input)), 0, hasDate(field) ? '◂ Datum' : 'Nu');
    field.querySelector('.cn-date-pop')?.remove();
    field.querySelector('.cn-date-anchor').append(panel);
    field.querySelector('.cn-date-shell').classList.add('cn-date-shell--open');

    // A field near the right edge keeps its clock on the screen, as the real one does.
    const { left, right } = panel.getBoundingClientRect();
    const shift = Math.min(left - 8, right - document.documentElement.clientWidth + 8);
    if (shift > 0) panel.style.left = `${-shift}px`;
}

function close(field) {
    field.querySelector('.cn-date-pop')?.remove();
    field.querySelector('.cn-date-shell').classList.remove('cn-date-shell--open');
}

function write(input, value) {
    input.value = value;
    const field = input.closest('.cn-date');
    if (hasDate(field)) return;

    const shown = field.querySelector('.cn-date-clear');
    if (value && !shown) field.querySelector('.cn-date-shell').insertAdjacentHTML('beforeend', cross);
    if (!value) shown?.remove();
}

const finish = input => write(input, text(complete(input.value, countOf(input)) ?? []));

function focus(input) {
    if (document.activeElement === input) return;
    isMovingFocus = true;
    input.focus();
    input.setSelectionRange(input.value.length, input.value.length);
    isMovingFocus = false;
}

function draw(panel, time, step) {
    panel.querySelector('.cn-clock-head').innerHTML = head(time, step);
    panel.querySelector('.cn-clock-dial').innerHTML = face(time, step);
    panel.querySelector('.cn-cal-hint').textContent = HINTS[step];
}

function read(panel) {
    const parts = [...panel.querySelectorAll('.cn-clock-part')];
    return [parts.map(part => Number(part.textContent)), parts.findIndex(part => part.matches('.cn-clock-part--active'))];
}

// The time follows the pointer; letting go moves on to the next part, and closes the clock after the last one.
function point(dial, event, isReleased) {
    const panel = dial.closest('.cn-clock');
    const [time, step] = read(panel);
    const box = dial.getBoundingClientRect();
    time[step] = aim(step, event.clientX - box.left - box.width / 2, event.clientY - box.top - box.height / 2);
    const isLast = step === time.length - 1;
    draw(panel, time, isReleased && !isLast ? step + 1 : step);

    const field = dial.closest('.cn-date');
    write(inputOf(field), text(time));
    // The click that belongs to this release must still land on the clock, not on what lies below it.
    if (isReleased && isLast) setTimeout(() => close(field), 120);
}

function click(event) {
    const field = event.target.closest('.cn-date');
    const input = field && inputOf(field);
    if (!input) return;

    const panel = event.target.closest('.cn-clock');
    const part = event.target.closest('.cn-clock-part');
    if (part) {
        draw(panel, read(panel)[0], [...panel.querySelectorAll('.cn-clock-part')].indexOf(part));
    } else if (event.target.closest('.cn-cal-action') && !hasDate(field)) {
        const now = new Date();
        write(input, text([now.getHours(), now.getMinutes(), now.getSeconds()].slice(0, countOf(input))));
        close(field);
    } else if (event.target.closest('.cn-date-clear') && !hasDate(field)) {
        write(input, '');
        close(field);
        focus(input);
    } else if (event.target.closest('.cn-date-shell') && (event.target === input || !hasDate(field))) {
        open(input);
        if (!isFixed(input)) focus(input);
    } else if (!event.target.closest('.cn-clock-dial')) {
        return;
    }
    // The page around it sees that this click has been answered.
    event.preventDefault();
}

function type(input) {
    const digits = input.value.slice(0, input.selectionStart).replace(/\D/g, '').length;
    const count = countOf(input);
    write(input, mask(input.value, count));

    let caret = 0;
    for (let seen = 0; seen < digits && caret < input.value.length; caret++) seen += /\d/.test(input.value[caret]);
    input.setSelectionRange(caret, caret);

    // The clock follows once the typed time needs no completing any more.
    const panel = input.closest('.cn-date').querySelector('.cn-clock');
    const time = complete(input.value, count) ?? nine(count);
    const isWhole = text(time) === input.value.padStart(text(time).length, '0');
    if (panel) draw(panel, isWhole ? time : nine(count), read(panel)[1]);
}

function press(event) {
    const field = event.target.closest('.cn-date');
    if (event.key === 'Enter') finish(event.target);
    else if (event.key === 'Escape' && field.querySelector('.cn-clock')) write(event.target, before.get(event.target) ?? event.target.value);
    else return;
    close(field);
}

function listen() {
    const dialOf = event => event.target.closest?.('.cn-clock-dial');
    document.addEventListener('pointerdown', event => {
        const dial = event.button === 0 && dialOf(event);
        if (!dial) return;
        dial.setPointerCapture(event.pointerId);
        point(dial, event, false);
    });
    document.addEventListener('pointermove', event => { if (dialOf(event)?.hasPointerCapture(event.pointerId)) point(dialOf(event), event, false); });
    document.addEventListener('pointerup', event => { if (dialOf(event)?.hasPointerCapture(event.pointerId)) point(dialOf(event), event, true); });
    // On a phone a tap beside the field does not take the caret out of it; leaving the field closes the clock.
    document.addEventListener('pointerdown', event => {
        const input = document.activeElement;
        if (isTime(input) && !input.closest('.cn-date').contains(event.target)) input.blur();
    });
    // The caret stays in the field while the clock is used.
    document.addEventListener('mousedown', event => {
        const field = event.target.closest('.cn-clock, .cn-date-clear')?.closest('.cn-date');
        if (field && inputOf(field)) event.preventDefault();
    });
    document.addEventListener('click', click, true);
    document.addEventListener('focusin', event => { if (isTime(event.target) && !isMovingFocus) open(event.target); });
    document.addEventListener('focusout', event => {
        if (!isTime(event.target) || isFixed(event.target)) return;
        finish(event.target);
        close(event.target.closest('.cn-date'));
    });
    document.addEventListener('input', event => { if (isTime(event.target)) type(event.target); });
    document.addEventListener('keydown', event => { if (isTime(event.target) && !isFixed(event.target)) press(event); });
}

if (globalThis.document) listen();
