(function () {
    const card = document.getElementById('pinCard');
    const dots = document.querySelectorAll('#pinDots .dot');
    const keys = document.querySelectorAll('.key[data-digit]');
    const deleteBtn = document.getElementById('pinDelete');
    const errorEl = document.getElementById('pinError');
    const heart = document.getElementById('heartSuccess');
    const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
    const returnUrl = card.dataset.returnUrl || '';

    let pin = '';
    let busy = false;

    function render() {
        dots.forEach((dot, i) => dot.classList.toggle('filled', i < pin.length));
    }

    function reset() {
        pin = '';
        render();
    }

    function showError(message) {
        errorEl.textContent = message;
        errorEl.hidden = false;
        card.classList.remove('shake');
        requestAnimationFrame(() => card.classList.add('shake'));
        reset();
        busy = false;
    }

    async function submitPin() {
        busy = true;
        try {
            const res = await fetch('/giris', {
                method: 'POST',
                headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
                body: new URLSearchParams({
                    pin,
                    returnUrl,
                    __RequestVerificationToken: tokenInput ? tokenInput.value : ''
                })
            });
            const data = await res.json();
            if (data.success) {
                card.classList.add('success');
                heart.classList.add('show');
                setTimeout(() => {
                    window.location.href = data.redirectUrl || '/anilar';
                }, 700);
            } else {
                showError(data.message || 'Yanlış PIN, tekrar dener misin?');
            }
        } catch {
            showError('Bir şeyler ters gitti, tekrar dener misin?');
        }
    }

    function addDigit(digit) {
        if (busy || pin.length >= 4) {
            return;
        }
        errorEl.hidden = true;
        pin += digit;
        render();
        if (pin.length === 4) {
            submitPin();
        }
    }

    function removeDigit() {
        if (busy) {
            return;
        }
        pin = pin.slice(0, -1);
        render();
    }

    keys.forEach((key) => {
        key.addEventListener('click', () => addDigit(key.dataset.digit));
    });

    deleteBtn.addEventListener('click', removeDigit);

    document.addEventListener('keydown', (e) => {
        if (e.key >= '0' && e.key <= '9') {
            addDigit(e.key);
        } else if (e.key === 'Backspace') {
            removeDigit();
        }
    });
})();
