import '@popperjs/core';
import 'bootstrap';
import 'bootstrap-icons/font/bootstrap-icons.css';
import 'bootstrap/dist/css/bootstrap.css';

// Custom CSS imports
import '../scss/site.scss';
import '../scss/TimeLine.scss'
document.addEventListener("DOMContentLoaded", () => {
    const toggleSideBtn = document.getElementById("toggleSidebarBtn");
    const sidebar = document.getElementById("sidebar");
    const mainContent = document.getElementById("mainContent");
    const footer = document.getElementById("footer");
    const navbarToggleBtn = document.getElementById("toggleNavbarBtn");

    // Initial state
    if (window.innerWidth < 768) {
        sidebar?.classList.add("hidden");
        toggleSideBtn?.classList.remove("moved"); // Start zonder 'moved' class op mobiel
    } else {
        sidebar?.classList.add("show");
        toggleSideBtn?.classList.add("moved"); // Start met 'moved' class op desktop
    }

    toggleSideBtn?.addEventListener("click", () => {
        const isShowing = sidebar?.classList.contains("show");

        sidebar?.classList.toggle("show");
        sidebar?.classList.toggle("hidden");
        mainContent?.classList.toggle("expanded");

        // Logica omgedraaid: voeg 'moved' class toe wanneer sidebar zichtbaar wordt
        if (isShowing) {
            toggleSideBtn.classList.remove("moved");
        } else {
            toggleSideBtn.classList.add("moved");
        }

        if (window.innerWidth >= 768) {
            footer?.classList.toggle("expanded");
        }
    });

    // Rest van je code blijft hetzelfde
    navbarToggleBtn?.addEventListener("click", () => {
        if (window.innerWidth < 768) {
            setTimeout(() => {
                toggleSideBtn?.classList.toggle("pushed-down");
            }, 20);
        }
    });

    window.addEventListener('resize', () => {
        if (window.innerWidth >= 768) {
            sidebar?.classList.remove("hidden");
            sidebar?.classList.add("show");
            toggleSideBtn?.classList.add("moved"); // Zorg dat button verplaatst is op desktop
            toggleSideBtn?.classList.remove("pushed-down");
        } else {
            if (!sidebar?.classList.contains("show")) {
                sidebar?.classList.add("hidden");
                toggleSideBtn?.classList.remove("moved"); // Zorg dat button niet verplaatst is op mobiel als sidebar verborgen is
            }
        }
    });
});




console.log('The \'site\' bundle has been loaded!');
