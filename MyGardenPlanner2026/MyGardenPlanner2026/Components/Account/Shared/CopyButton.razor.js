// JavaScript for CopyButton component
// Kopierer teksten i elementet, som knappens data-copy-target peger på. Eventdelegering på document,
// så modulet kun skal indlæses én gang og virker efter enhanced navigation.
document.addEventListener('click', async (event) => {
    const button = event.target.closest('[data-copy-target]');
    if (!button) {
        return;
    }

    const source = document.getElementById(button.dataset.copyTarget);
    if (!source) {
        return;
    }

    const original = button.dataset.originalText ?? button.textContent;
    button.dataset.originalText = original;

    try {
        await navigator.clipboard.writeText(source.textContent.trim());
        button.textContent = button.dataset.copiedText;
    } catch {
        button.textContent = button.dataset.failedText;
    }

    setTimeout(() => { button.textContent = original; }, 2000);
});