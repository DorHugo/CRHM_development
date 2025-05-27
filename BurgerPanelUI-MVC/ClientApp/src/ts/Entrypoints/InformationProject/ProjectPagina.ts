document.addEventListener('DOMContentLoaded', function () {
    // Voorkom standaard gedrag van tab links
    document.querySelectorAll('.panel-nav .nav-link').forEach(function (link) {
        link.addEventListener('click', function (e) {
            e.preventDefault();
            document.querySelectorAll('.panel-nav .nav-link').forEach(function (el) {
                el.classList.remove('active');
            });
            document.querySelectorAll('.tab-pane').forEach(function (el) {
                el.classList.remove('show', 'active');
            });
            link.classList.add('active');
            const target = link.getAttribute('href');
            if (target) {
                // Speciale behandeling voor tijdlijn tab
                if (target === '#tijdlijn') {
                    loadTimelinePartial();
                } else if (target === '#documenten') {
                    loadDocumentsPartial()
                } else if (target == "#resultaten") {
                    loadResultsPartial()
                } else if (target == "#nieuws") {
                    loadAankondigenPartial()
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

    function loadResultsPartial() {
        const panelId = document.getElementById('PanelId') as HTMLInputElement;

        fetch(`/api/Organizations/GetResults/${panelId.value}`)
            .then(response => response.text())
            .then(html => {
                const ResultsSection = document.querySelector('#resultaten') as HTMLElement;
                ResultsSection.innerHTML = html;
                ResultsSection.classList.add('show', 'active');
            })
            .catch(error => {
                console.error('Error loading timeline:', error);
                const ResultsSection = document.querySelector('#resultaten') as HTMLElement;
                ResultsSection.classList.add('show', 'active');
            });
    }

    function loadAankondigenPartial() {
        const panelId = document.getElementById('PanelId') as HTMLInputElement;

        fetch(`/api/Organizations/GetAnnouncements/${panelId.value}`)
            .then(response => response.text())
            .then(html => {
                const tijdlijnSection = document.querySelector('#nieuws') as HTMLElement;
                tijdlijnSection.innerHTML = html;
                tijdlijnSection.classList.add('show', 'active');
            })
            .catch(error => {
                console.error('Error loading timeline:', error);
                const tijdlijnSection = document.querySelector('#nieuws') as HTMLElement;
                tijdlijnSection.classList.add('show', 'active');
            });
    }
});
