// The gallery's own behaviour, the same in the running gallery and in the static
// file: turning to the page that the address names, language, look, theme, search and
// showing a feature. The static file (data-static on the body) shows stored
// states of an example; the running gallery does the steps to the real control.
(() => {
    const root = document.documentElement;
    const isStatic = document.body.hasAttribute('data-static');
    const home = document.title;
    let app; // the running gallery, which draws the page that is open

    const remember = (key, value) => { try { localStorage.setItem(`cn-gallery-${key}`, value); } catch { /* a private window */ } };
    const recall = key => { try { return localStorage.getItem(`cn-gallery-${key}`); } catch { return null; } };
    const pause = time => new Promise(done => setTimeout(done, time));

    // ---------- Language, look and theme ----------

    function press(kind, value) {
        for (const button of document.querySelectorAll(`.gallery-head [data-${kind}]`)) {
            const on = button.dataset[kind] === value;
            button.classList.toggle('cn-view-switch__option--active', on);
            button.setAttribute('aria-pressed', on);
        }
        remember(kind, value);
    }

    function setLanguage(language) {
        root.lang = language;
        press('language', language);
        nameTab();
    }

    // CretNet's own look, or that of an invented customer (look-bakery.css).
    function setLook(look) {
        if (look === 'own') delete root.dataset.look;
        else root.dataset.look = look;
        press('look', look);
    }

    function setTheme(theme) {
        if (theme === 'system') root.removeAttribute('data-cn-theme');
        else root.setAttribute('data-cn-theme', theme);
        press('theme', theme);
    }

    // ---------- Pages ----------

    const overview = () => document.getElementById('overview');
    const linkOf = id => document.querySelector(`.gallery-nav [data-entry="${CSS.escape(id)}"]`);
    const searchBox = () => document.querySelector('[data-search]');
    let open = ''; // the control whose page is open
    let overviewAt = 0;

    function nameTab() {
        const title = document.querySelector(`.gallery-entry:not([hidden]) h1 [lang="${root.lang}"]`)?.textContent;
        document.title = title ? `${title} · ${home}` : home;
    }

    function layOut() {
        const isSearching = Boolean(searchBox().value.trim());
        overview().hidden = Boolean(open) && !isSearching;
        for (const entry of document.querySelectorAll('.gallery-entry')) entry.hidden = isSearching || entry.id !== open;
        nameTab();
    }

    // The address names the page: #cndatagrid is that control, #actions a group of the overview.
    async function turn() {
        const id = decodeURIComponent(location.hash.slice(1));
        if (!open) overviewAt = scrollY;
        open = linkOf(id) ? id : '';
        for (const link of document.querySelectorAll('.gallery-nav [data-entry]')) {
            if (link.dataset.entry === open) link.setAttribute('aria-current', 'page');
            else link.removeAttribute('aria-current');
        }
        linkOf(open)?.scrollIntoView({ block: 'nearest' });
        layOut();
        await app?.invokeMethodAsync('Turn', open);
        layOut();
        if (open) scrollTo(0, 0);
        else if (id) document.getElementById(id)?.scrollIntoView();
        else scrollTo(0, overviewAt);
    }

    // Typing shows the overview with what matches, over the page that is open.
    function search(text) {
        const words = text.toLowerCase().split(/\s+/).filter(Boolean);
        const isEmpty = list => !list.querySelector('[data-card]:not([hidden]), [data-entry]:not([hidden])');
        for (const card of document.querySelectorAll('[data-card]')) {
            card.hidden = !words.every(word => card.dataset.words.includes(word));
            linkOf(card.dataset.card).hidden = card.hidden;
        }
        for (const cards of document.querySelectorAll('.gallery-cards')) cards.hidden = cards.previousElementSibling.hidden = isEmpty(cards);
        for (const group of document.querySelectorAll('.gallery-nav-group')) group.hidden = isEmpty(group);
        document.querySelector('.gallery-nothing').hidden = !isEmpty(overview());
        layOut();
        if (words.length) scrollTo(0, 0);
    }

    function stopSearching() {
        if (!searchBox().value) return;
        searchBox().value = '';
        search('');
    }

    // ---------- Showing a feature ----------

    // A dialog and a toast of the running gallery stand outside the example, at the end of the page.
    const inExample = selector => [...document.querySelectorAll(selector)]
        .filter(part => part.closest('.gallery-entry:not([hidden]) .gallery-stage') || !part.closest('.gallery'));

    function point(selector) {
        for (const part of document.querySelectorAll('.gallery-pointed')) part.classList.remove('gallery-pointed');
        if (selector) for (const part of inExample(selector)) part.classList.add('gallery-pointed');
    }

    // The example has to be in sight to see what a line does.
    async function reveal(stage) {
        const above = stage.getBoundingClientRect().top - Number.parseFloat(getComputedStyle(root).scrollPaddingTop);
        if (above >= 0) return;
        scrollBy({ top: above, behavior: matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth' });
        await pause(120);
        for (let at = -1; at !== scrollY; await pause(60)) at = scrollY;
    }

    // What an earlier step opens may take a moment.
    async function found(selector) {
        for (let tries = 0; tries < 25; tries++) {
            const [part] = inExample(selector);
            if (part) return part;
            await pause(40);
        }
        return null;
    }

    function act(part, { action, value }) {
        // Some parts keep the caret where it is, such as a day in the calendar of a field.
        if (part.dispatchEvent(new MouseEvent('mousedown', { bubbles: true, cancelable: true }))) part.focus?.({ preventScroll: true });
        switch (action) {
            case 'Click':
                part.dispatchEvent(new MouseEvent('click', { bubbles: true, cancelable: true }));
                break;
            case 'Press':
                part.dispatchEvent(new KeyboardEvent('keydown', { key: value, bubbles: true, cancelable: true }));
                break;
            default:
                if (part.type === 'checkbox') part.checked = value.toLowerCase() === 'true';
                else part.value = value;
                part.dispatchEvent(new Event(action === 'Type' ? 'input' : 'change', { bubbles: true }));
        }
    }

    // What opened takes room in the example, so it does not cover the line that explains it.
    function makeRoom(stage) {
        const { top, bottom } = stage.getBoundingClientRect();
        const lowest = Math.max(...[...stage.querySelectorAll('*')]
            .filter(part => /fixed|absolute/.test(getComputedStyle(part).position))
            .map(part => part.getBoundingClientRect().bottom));
        if (lowest > bottom) stage.style.minHeight = `${lowest - top + 22}px`;
    }

    // Does the steps of a feature to the real control, one after the other, so a person can follow them.
    let played = 0;
    async function play(steps, points) {
        const turnOfMine = ++played;
        const stage = document.querySelector('.gallery-stage');
        stage.style.minHeight = '';
        point(null);
        await reveal(stage);
        for (const step of steps) {
            const part = await found(step.selector);
            if (!part || turnOfMine !== played) return;
            act(part, step);
            await pause(step.action === 'Type' ? 500 : 350);
            makeRoom(stage);
        }
        if (points && await found(points) && turnOfMine === played) point(points);
    }

    // What opens in a stored example stays on the screen, and pushes the text below it down instead of covering it.
    function fit(stage) {
        for (const panel of stage.querySelectorAll('.cn-date-pop:not([style])')) {
            const { left, right } = panel.getBoundingClientRect();
            const shift = Math.min(left - 8, right - root.clientWidth + 8);
            if (shift > 0) panel.style.left = `${-shift}px`;
        }
        stage.style.minHeight = stage.room ? `${stage.room}px` : '';
        if (stage.scrollHeight > stage.clientHeight) stage.style.minHeight = `${stage.scrollHeight + 18}px`;
    }

    // The start of a stored example, or one of its features; the same feature again returns to the start.
    function show(entry, button) {
        const stage = entry.querySelector('.gallery-stage');
        const shown = button && button.getAttribute('aria-pressed') !== 'true' ? button : null;
        const state = shown && entry.querySelector(`template[data-state="${shown.dataset.feature}"]`);
        stage.innerHTML = state ? state.innerHTML : stage.start;
        stage.room = Number(state?.dataset.height ?? 0);
        fit(stage);
        for (const other of entry.querySelectorAll('[data-feature]')) other.setAttribute('aria-pressed', other === shown);
        point(shown?.dataset.points);
        reveal(stage);
    }

    // The clock opens and closes by itself. The room it took goes a moment later, so that the click
    // that closed it still lands on what the person aimed at.
    const changes = new MutationObserver(records => {
        const moved = records.filter(record => record.target.matches('.cn-date-anchor')).map(record => record.target.closest('.gallery-stage'));
        for (const stage of new Set(moved.filter(Boolean))) {
            const height = stage.offsetHeight;
            clearTimeout(stage.shrinking);
            fit(stage);
            if (stage.offsetHeight < height) {
                stage.style.minHeight = `${height}px`;
                stage.shrinking = setTimeout(() => fit(stage), 300);
            }
        }
    });
    for (const stage of isStatic ? document.querySelectorAll('.gallery-stage') : []) {
        stage.start = stage.innerHTML;
        changes.observe(stage, { childList: true, subtree: true });
        // On a phone, Safari gives no click to an element when nothing around it but the document listens.
        stage.addEventListener('click', () => { });
    }
    addEventListener('resize', () => { for (const stage of document.querySelectorAll('.gallery-entry:not([hidden]) .gallery-stage[style]')) fit(stage); });

    // ---------- Listening ----------

    document.addEventListener('click', event => {
        const target = event.target;
        const choice = target.closest('.gallery-head :is([data-language], [data-look], [data-theme])');
        if (choice?.dataset.language) return setLanguage(choice.dataset.language);
        if (choice?.dataset.look) return setLook(choice.dataset.look);
        if (choice?.dataset.theme) return setTheme(choice.dataset.theme);

        const isAnswered = event.defaultPrevented; // by the clock of the static file
        const isExample = target.closest('.gallery-stage') || !target.closest('.gallery');
        // A link of an example leads nowhere, and a stored form has no application to go to.
        if (isExample && target.closest(isStatic ? 'a, [type="submit"]' : 'a')) event.preventDefault();
        if (!isExample && target.closest('a')) return stopSearching();
        if (!isStatic) {
            if (isExample && event.isTrusted) point(null);
            return;
        }

        const entry = target.closest('.gallery-entry');
        const feature = target.closest('[data-feature]');
        if (feature) return show(entry, feature);
        if (!entry || !isExample || isAnswered) return;

        const trigger = [...entry.querySelectorAll('[data-trigger]')].find(button => target.closest(button.dataset.trigger));
        const isOpen = entry.querySelector('[data-feature][aria-pressed="true"]');
        if (trigger) show(entry, trigger);
        else if (isOpen && target.closest('button, .cn-overlay-backdrop, .cn-panel-scrim')) show(entry, null);
    });

    document.addEventListener('input', event => {
        if (event.target === searchBox()) search(event.target.value);
    });
    document.addEventListener('keydown', event => {
        if (event.target !== searchBox() || event.key !== 'Enter') return;
        const first = document.querySelector('[data-card]:not([hidden]) a');
        if (first && event.target.value.trim()) first.click();
    });

    function start() {
        setLanguage(recall('language') ?? (navigator.language?.toLowerCase().startsWith('nl') ? 'nl' : 'en'));
        setLook(recall('look') ?? 'own');
        setTheme(recall('theme') ?? 'system');
        if (!searchBox()) return; // the running gallery is still loading
        addEventListener('hashchange', turn);
        turn();
    }

    globalThis.cnGallery = {
        play,
        // The running gallery calls this once it has drawn its first page.
        start(gallery) {
            app = gallery;
            start();
        },
    };
    start();
})();
