import '@popperjs/core';
import 'bootstrap';
import 'bootstrap-icons/font/bootstrap-icons.css';
import 'bootstrap/dist/css/bootstrap.css';

// Custom CSS imports
import '../scss/site.scss';
import '../scss/TimeLine.scss'

document.addEventListener("DOMContentLoaded", () => {
    const toggleSideBtn = document.getElementById("toggleSidebarBtn") as HTMLButtonElement;
    const sidebar = document.getElementById("sidebar");
    const mainContent = document.getElementById("mainContent");
    const footer = document.getElementById("footer");
    const navbarToggleBtn = document.getElementById("toggleNavbarBtn");



    toggleSideBtn?.addEventListener("click", () => {
        sidebar?.classList.toggle("hidden");
        mainContent?.classList.toggle("expanded");
        footer?.classList.toggle("expanded");
        toggleSideBtn.classList.toggle("moved");
    });

    navbarToggleBtn?.addEventListener("click", () => {
        setTimeout(() => {
        toggleSideBtn.classList.toggle("pushed-down");
        }, 20);
    });
});




console.log('The \'site\' bundle has been loaded!');
