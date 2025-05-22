document.addEventListener('DOMContentLoaded', function() {
    // Voorkom standaard gedrag van tab links
    document.querySelectorAll('.panel-nav .nav-link').forEach(function(link) {
        link.addEventListener('click', function(e) {
            e.preventDefault();

            // Verwijder active class van alle tabs en panes
            document.querySelectorAll('.panel-nav .nav-link').forEach(function(el) {
                el.classList.remove('active');
            });
            document.querySelectorAll('.tab-pane').forEach(function(el) {
                el.classList.remove('show', 'active');
            });

            // Voeg active class toe aan geklikte tab
            link.classList.add('active');

            // Toon bijbehorend pane
            const target = link.getAttribute('href');
            if (target) {
                // Speciale behandeling voor tijdlijn tab
                if (target === '#tijdlijn') {
                    loadTimelinePartial();
                } else if(target === '#documenten'){
                    loadDocumentsPartial()
                } else {
                    const tabPane = document.querySelector(target);
                    if (tabPane) {
                        tabPane.classList.add('show', 'active');
                    }
                }
            }
        });
    });

    // Functie om de tijdlijn partial te laden
    function loadTimelinePartial() {
        const panelId = document.getElementById('PanelId') as HTMLInputElement;

        fetch(`/api/Organizations/GetTimeLine/${panelId.value}`)
            .then(response => response.text())
            .then(html => {
                const tijdlijnSection = document.querySelector('#tijdlijn') as HTMLElement;
                tijdlijnSection.innerHTML = html;
                tijdlijnSection.classList.add('show', 'active');
            })
            .catch(error => {
                console.error('Error loading timeline:', error);
                const tijdlijnSection = document.querySelector('#tijdlijn') as HTMLElement;
                tijdlijnSection.classList.add('show', 'active');
            });
    }

function loadDocumentsPartial() {
    const panelId = document.getElementById('PanelId') as HTMLInputElement;

    fetch(`/api/Organizations/GetDocuments/${panelId.value}`)
        .then(response => response.text())
        .then(html => {
            const DocumentsSection = document.querySelector('#documenten') as HTMLElement;
            DocumentsSection.innerHTML = html;
            DocumentsSection.classList.add('show', 'active');
        })
        .catch(error => {
            console.error('Error loading timeline:', error);
            const DocumentsSection = document.querySelector('#documenten') as HTMLElement;
            DocumentsSection.classList.add('show', 'active');
        });
}
});
