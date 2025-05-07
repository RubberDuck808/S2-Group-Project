
const menuButton = document.querySelector('.arrow-button');
const sideMenu = document.getElementById('sideMenu');
const overlay = document.getElementById('overlay');

function toggleMenu() {
    const isActive = sideMenu.classList.toggle('active');
    overlay.style.display = isActive ? 'block' : 'none';
    menuButton.classList.toggle('open', isActive); // Restore animation class toggle
}

menuButton.addEventListener('click', toggleMenu);
