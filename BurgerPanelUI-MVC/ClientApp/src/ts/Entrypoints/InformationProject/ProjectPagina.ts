import {
    loadAankondigenPartial,
    loadDocumentsPartial,
    loadResultsPartial,
    loadTimelinePartial
} from "../../Modules/ProjectPaginaModule";

import '../../../scss/ProjectPagina.scss'

document.querySelectorAll('.panel-nav .nav-link').forEach(async function (link) {
    link.addEventListener('click', async function (e) {
        e.preventDefault();
        document.querySelectorAll('.panel-nav .nav-link').forEach(el => {
            el.classList.remove('active');
        });
        document.querySelectorAll('.tab-pane').forEach(el => {
            el.classList.remove('show', 'active');
        });
        link.classList.add('active');

        const panelId = document.getElementById('PanelId') as HTMLInputElement;
        const target = link.getAttribute('href');
        if (target) {
            switch (target) {
                case '#tijdlijn':
                    await loadTimelinePartial(panelId.value);
                    break;
                case '#documenten':
                    await loadDocumentsPartial(panelId.value);
                    break;
                case '#resultaten':
                    await loadResultsPartial(panelId.value);
                    break;
                case '#nieuws':
                    await loadAankondigenPartial(panelId.value);
                    break;
                default:
                    const tabPane = document.querySelector(target);
                    if (tabPane) {
                        tabPane.classList.add('show', 'active');
                    }
                    break;

            }
        }
    });
});

   
