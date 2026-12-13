// Підтвердження небезпечних дій: <form data-confirm="Текст питання">
document.addEventListener('submit', function (e) {
    const form = e.target;
    const text = form.getAttribute && form.getAttribute('data-confirm');
    if (text && !window.confirm(text)) e.preventDefault();
});

// VIN-код вводиться великими літерами: перетворюємо введені символи одразу
document.addEventListener('input', function (e) {
    const el = e.target;
    if (el.matches && el.matches('input.text-uppercase')) {
        const pos = el.selectionStart;
        el.value = el.value.toUpperCase();
        el.setSelectionRange(pos, pos);
    }
});
