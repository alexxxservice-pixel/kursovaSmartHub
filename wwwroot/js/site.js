// ─── MODAL ───
function openModal() {
    const modal = document.getElementById('modal');
    if (modal) {
        modal.classList.add('open');
        setTimeout(() => {
            const first = modal.querySelector('input[autofocus], input:not([type="hidden"]):not([type="checkbox"])');
            if (first) first.focus();
        }, 50);
    }
}

function closeModal(e) {
    if (e && e.target !== document.getElementById('modal')) return;
    const modal = document.getElementById('modal');
    if (modal) modal.classList.remove('open');
}

// Close modal on Escape key
document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') {
        const modal = document.getElementById('modal');
        if (modal) modal.classList.remove('open');
    }
});
