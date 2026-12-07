for (const visual of document.querySelectorAll('.loyalty-vehicle-image[data-vehicle-logo]')) {
    if (!visual.dataset.vehicleLogo) continue;
    const logo = new Image();
    logo.alt = '';
    logo.referrerPolicy = 'no-referrer';
    logo.addEventListener('load', () => visual.replaceChildren(logo), { once: true });
    logo.src = visual.dataset.vehicleLogo;
}
