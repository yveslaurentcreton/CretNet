// The small behaviours of the gallery page: language, theme, search and
// pointing at a part of an example. In the static file (data-static on the
// body) it also shows the recorded states of an example.
(() => {
    const root = document.documentElement;
    const isStatic = document.body.hasAttribute('data-static');

    const remember = (key, value) => { try { localStorage.setItem(`cn-gallery-${key}`, value); } catch { /* a private window */ } };
    const recall = key => { try { return localStorage.getItem(`cn-gallery-${key}`); } catch { return null; } };

    function press(kind, value) {
        for (const button of document.querySelectorAll(`[data-${kind}]`)) {
            const on = button.dataset[kind] === value;
            button.classList.toggle('cn-view-switch__option--active', on);
            button.setAttribute('aria-pressed', on);
        }
        remember(kind, value);
    }

    function setLanguage(language) {
        root.lang = language;
        press('language', language);
    }

    function setTheme(theme) {
        if (theme === 'system') root.removeAttribute('data-cn-theme');
        else root.setAttribute('data-cn-theme', theme);
        press('theme', theme);
    }

    function search(text) {
        const words = text.toLowerCase().split(/\s+/).filter(Boolean);
        for (const entry of document.querySelectorAll('.gallery-entry')) {
            entry.words ??= [...entry.querySelectorAll('.gallery-entry-head, .gallery-purpose, .gallery-features, .gallery-options code')]
                .map(part => part.textContent).join(' ').toLowerCase();
            entry.hidden = !words.every(word => entry.words.includes(word));
            document.querySelector(`.gallery-nav [data-entry="${entry.id}"]`).hidden = entry.hidden;
        }
        for (const group of document.querySelectorAll('.gallery-nav-group')) {
            group.hidden = !group.querySelector('[data-entry]:not([hidden])');
            document.getElementById(group.querySelector('.gallery-nav-title').hash.slice(1)).hidden = group.hidden;
        }
    }

    function point(stage, selector) {
        for (const part of stage.querySelectorAll('.gallery-pointed')) part.classList.remove('gallery-pointed');
        if (selector) for (const part of stage.querySelectorAll(selector)) part.classList.add('gallery-pointed');
    }

    // What opens in an example pushes the explanation below it down instead of covering it.
    function fit(stage) {
        stage.style.minHeight = stage.room ? `${stage.room}px` : '';
        if (stage.scrollHeight > stage.clientHeight) stage.style.minHeight = `${stage.scrollHeight + 18}px`;
    }

    // The start of an example, or one of its features; the same feature again returns to the start.
    function show(entry, button) {
        const stage = entry.querySelector('.gallery-stage');
        const shown = button && button.getAttribute('aria-pressed') !== 'true' ? button : null;
        const state = shown && entry.querySelector(`template[data-state="${shown.dataset.feature}"]`);
        stage.innerHTML = state ? state.innerHTML : stage.start;
        stage.room = Number(state?.dataset.height ?? 0);
        fit(stage);
        for (const other of entry.querySelectorAll('[data-feature]')) other.setAttribute('aria-pressed', other === shown);
        point(stage, shown?.dataset.points);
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
    addEventListener('resize', () => { for (const stage of document.querySelectorAll('.gallery-stage[style]')) fit(stage); });

    document.addEventListener('click', event => {
        const target = event.target;
        const choice = target.closest('[data-language], [data-theme]');
        if (choice?.dataset.language) return setLanguage(choice.dataset.language);
        if (choice?.dataset.theme) return setTheme(choice.dataset.theme);

        const entry = target.closest('.gallery-entry');
        if (!entry) return;

        const feature = target.closest('[data-feature]');
        if (!isStatic) {
            if (feature) {
                const on = feature.getAttribute('aria-pressed') !== 'true';
                setTimeout(() => point(entry.querySelector('.gallery-stage'), on ? feature.dataset.points : null), 60);
            }
            return;
        }

        if (feature) return show(entry, feature);
        if (!target.closest('.gallery-stage') || event.defaultPrevented) return;
        if (target.closest('a, [type="submit"]')) event.preventDefault();

        const trigger = [...entry.querySelectorAll('[data-trigger]')].find(button => target.closest(button.dataset.trigger));
        const isOpen = entry.querySelector('[data-feature][aria-pressed="true"]');
        if (trigger) show(entry, trigger);
        else if (isOpen && target.closest('button, .cn-overlay-backdrop, .cn-panel-scrim')) show(entry, null);
    });

    document.addEventListener('input', event => {
        if (event.target.matches('[data-search]')) search(event.target.value);
    });

    // The running gallery calls this once more when its buttons and entries are there.
    function ready() {
        setLanguage(recall('language') ?? (navigator.language?.toLowerCase().startsWith('nl') ? 'nl' : 'en'));
        setTheme(recall('theme') ?? 'system');
        if (!isStatic && location.hash) document.getElementById(location.hash.slice(1))?.scrollIntoView();
    }

    globalThis.cnGallery = { ready };
    ready();
})();
