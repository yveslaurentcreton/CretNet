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

    // The start of an example, or one of its features; the same feature again returns to the start.
    function show(entry, button) {
        const stage = entry.querySelector('.gallery-stage');
        entry.start ??= stage.innerHTML;
        const shown = button && button.getAttribute('aria-pressed') !== 'true' ? button : null;
        const state = shown && entry.querySelector(`template[data-state="${shown.dataset.feature}"]`);
        stage.innerHTML = state ? state.innerHTML : entry.start;
        stage.style.minHeight = state && state.dataset.height ? `${state.dataset.height}px` : '';
        for (const other of entry.querySelectorAll('[data-feature]')) other.setAttribute('aria-pressed', other === shown);
        point(stage, shown?.dataset.points);
    }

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
        if (!target.closest('.gallery-stage')) return;
        if (target.closest('a, [type="submit"]')) event.preventDefault();

        const trigger = [...entry.querySelectorAll('[data-trigger]')].find(button => target.closest(button.dataset.trigger));
        const isOpen = entry.querySelector('[data-feature][aria-pressed="true"]');
        if (trigger) show(entry, trigger);
        else if (isOpen && target.closest('button, .cn-overlay-backdrop, .cn-panel-scrim')) show(entry, null);
    });

    document.addEventListener('input', event => {
        if (event.target.matches('[data-search]')) search(event.target.value);
    });

    setLanguage(recall('language') ?? (navigator.language?.toLowerCase().startsWith('nl') ? 'nl' : 'en'));
    setTheme(recall('theme') ?? 'system');
})();
