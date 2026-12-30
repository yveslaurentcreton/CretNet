// What a finger can do with the controls, for the whole application: pull a window down (CnDialogHost) and swipe a row or
// a page (CnSwipe). It listens on the page, so a list with a thousand rows needs no more than one with three. CnTouch loads
// it for the first control that needs it.

const phone = matchMedia('(max-width: 760px)');
const element = (event) => (event.isPrimary && event.target instanceof Element ? event.target : null);

// ---- a window. On a phone it comes from below (cn-ui.css) and goes away with the thumb: pulled down by its title, far or
// fast enough, it closes as its cross does.
const FAR = 110;            // how far down before letting go closes it
let pull;

function pullStart(event) {
    const title = phone.matches && element(event)?.closest('.cn-dialog-header');
    if (!title || event.target.closest('button, a, input, select, textarea')) return;
    pull = { sheet: title.parentElement, id: event.pointerId, y: event.clientY, since: event.timeStamp, by: 0 };
}

function pullMove(event) {
    if (pull?.id !== event.pointerId) return;
    pull.by = Math.max(0, event.clientY - pull.y);
    pull.sheet.style.transition = 'none';
    pull.sheet.style.transform = `translateY(${pull.by}px)`;
}

function pullEnd(event) {
    if (pull?.id !== event.pointerId) return;
    const { sheet, by, since } = pull;
    pull = undefined;
    const fast = by > 40 && by / (event.timeStamp - since) > .6;
    sheet.style.transition = '';
    if (event.type === 'pointerup' && (by > FAR || fast)) {
        sheet.style.transform = 'translateY(105%)';
        setTimeout(() => sheet.querySelector('.cn-dialog-close')?.click(), 180);
    } else {
        sheet.style.transform = '';
    }
}

// ---- a swipe. The browser keeps up and down for scrolling (touch-action), so a swipe starts only when the finger goes
// sideways. Far enough, and letting go presses the hidden button of that side.
const START = 12;           // how far before it counts as a swipe
const ROW = 88;             // how far a row goes before letting go does something
const PAGE = 56;            // the same for a page or a day
let swipe;

const button = (at, by) => at.querySelector(`:scope > [data-cn-swipe="${by > 0 ? 'right' : 'left'}"]`);
const front = (at) => at.querySelector(':scope > .cn-swipe-front');

function swipeStart(event) {
    const at = event.pointerType !== 'mouse' && element(event)?.closest('.cn-swipe');
    if (!at || event.target.closest('input[type="range"], [draggable="true"], .cn-no-swipe')) return;
    swipe = { at, id: event.pointerId, x: event.clientX, y: event.clientY, by: 0, row: at.classList.contains('cn-swipe--row') };
}

function swipeMove(event) {
    if (swipe?.id !== event.pointerId) return;
    const by = event.clientX - swipe.x;
    if (!swipe.mine) {
        if (Math.abs(event.clientY - swipe.y) > START) { swipe = undefined; return; }
        if (Math.abs(by) <= START) return;
        if (!button(swipe.at, by)) { swipe = undefined; return; }
        swipe.mine = true;
        swipe.at.classList.add('is-moving');
    }
    swipe.by = button(swipe.at, by) ? by : 0;
    front(swipe.at).style.transition = 'none';
    front(swipe.at).style.transform = `translateX(${swipe.row ? swipe.by : swipe.by * .6}px)`;
    swipe.at.classList.toggle('is-far', Math.abs(swipe.by) > (swipe.row ? ROW : PAGE));
}

function swipeEnd(event) {
    if (swipe?.id !== event.pointerId) return;
    const { at, by, mine } = swipe;
    swipe = undefined;
    if (!mine) return;

    // The click that follows is of the same finger, and would open what lies under it.
    const quiet = (click) => { click.stopPropagation(); click.preventDefault(); };
    addEventListener('click', quiet, { capture: true, once: true });
    setTimeout(() => removeEventListener('click', quiet, { capture: true }), 80);

    const far = event.type === 'pointerup' && at.classList.contains('is-far');
    front(at).style.transition = '';
    front(at).style.transform = '';
    at.classList.remove('is-far');
    setTimeout(() => at.classList.remove('is-moving'), 280);
    if (far) setTimeout(() => button(at, by)?.click(), 90);
}

addEventListener('pointerdown', (event) => { pullStart(event); swipeStart(event); });
addEventListener('pointermove', (event) => { pullMove(event); swipeMove(event); });
for (const end of ['pointerup', 'pointercancel']) addEventListener(end, (event) => { pullEnd(event); swipeEnd(event); });

// ---- the keyboard of a phone lies over the page. A window stands above it, and is no higher than what one can see.
const view = window.visualViewport;
function fit() {
    const page = document.documentElement.style;
    page.setProperty('--cn-keyboard', `${Math.max(0, Math.round(innerHeight - view.height - view.offsetTop))}px`);
    page.setProperty('--cn-in-sight', `${Math.round(view.height)}px`);
}
if (view) {
    view.addEventListener('resize', fit);
    view.addEventListener('scroll', fit);
    fit();
}
