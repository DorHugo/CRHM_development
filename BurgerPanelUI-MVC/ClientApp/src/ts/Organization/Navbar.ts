// sidebar.ts
// Blijft hetzelfde - geen wijzigingen nodig voor deze aanpassingen.
// Dit is alleen nodig voor geavanceerdere interacties.

document.addEventListener('DOMContentLoaded', () => {
    const sidebarElement = document.getElementById('appSidebar');

    if (sidebarElement) {
        // Luister naar Bootstrap events als je specifieke dingen wilt doen
        // wanneer de offcanvas wordt getoond of verborgen.
        sidebarElement.addEventListener('show.bs.offcanvas', () => {
            console.log('Sidebar (links) wordt geopend');
            // Voeg hier eventueel custom logica toe
        });

        sidebarElement.addEventListener('shown.bs.offcanvas', () => {
            console.log('Sidebar (links) is volledig geopend');
        });

        sidebarElement.addEventListener('hide.bs.offcanvas', () => {
            console.log('Sidebar (links) wordt gesloten');
            // Voeg hier eventueel custom logica toe
        });

        sidebarElement.addEventListener('hidden.bs.offcanvas', () => {
            console.log('Sidebar (links) is volledig gesloten');
        });
    }

    // De toggle knop wordt afgehandeld door Bootstrap's data-bs-* attributen.
    // Geen extra JS nodig voor de knop zelf.
});