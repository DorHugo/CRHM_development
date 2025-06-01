import { PostRequestWithBody } from "../Modules/RestApi";
import { Modal } from 'bootstrap'; // Import Bootstrap Modal
import '../../scss/MyPanels.scss';

const panelTopic = document.getElementById("panelTopic") as HTMLInputElement;
const panelObjective = document.getElementById("panelObjective") as HTMLInputElement;
const startDate = document.getElementById("startDate") as HTMLInputElement;
const endDate = document.getElementById("endDate") as HTMLInputElement;
const addPanelButton = document.getElementById("submitPanel") as HTMLButtonElement;
const createPanelForm = document.getElementById("createPanelForm") as HTMLFormElement;

// PanelsList en addPanelPlaceholderCol kunnen null zijn als de lijst leeg start
// en de 'else' branch in CSHTML wordt gerendered.
// We selecteren ze hier, maar controleren op hun bestaan voordat we ze gebruiken.
let panelsList = document.getElementById("PanelsList") as HTMLDivElement | null;
let addPanelPlaceholderCol = document.getElementById("addPanelPlaceholderCol") as HTMLDivElement | null;

// Initialiseer de Bootstrap modal
const createPanelModalElement = document.getElementById('createPanelModal');
let createPanelBsModal: Modal | null = null;
if (createPanelModalElement) {
    createPanelBsModal = new Modal(createPanelModalElement);
}


addPanelButton.addEventListener("click", async (e) => {
    e.preventDefault();

    if (validateForm()) {
        const newPanel: CreatePanelDto = {
            topic: panelTopic.value,
            objective: panelObjective.value,
            startDate: startDate.value,
            endDate: endDate.value,
        };

        try {
            const panelId: string | null = await PostRequestWithBody(`/api/PanelManagement/CreatePanel`, newPanel, true);

            if (panelId) {
                // Zorg ervoor dat PanelsList en addPanelPlaceholderCol bestaan
                // Dit is vooral belangrijk als de lijst leeg was.
                if (!panelsList) {
                    panelsList = document.getElementById("PanelsList") as HTMLDivElement | null;
                }
                if (!addPanelPlaceholderCol) {
                    addPanelPlaceholderCol = document.getElementById("addPanelPlaceholderCol") as HTMLDivElement | null;
                }

                if (panelsList && addPanelPlaceholderCol) {
                    // Als de PanelsList verborgen was (omdat er geen panelen waren), maak hem zichtbaar
                    if (panelsList.classList.contains('d-none')) {
                        panelsList.classList.remove('d-none');
                        // Verberg de "Er zijn momenteel geen panelen" melding en knop
                        const emptyStateAlert = document.querySelector('.alert.alert-info[role="alert"]');
                        const emptyStateButton = document.querySelector('.text-center.mt-4 button[data-bs-target="#createPanelModal"]');
                        if (emptyStateAlert) (emptyStateAlert as HTMLElement).style.display = 'none';
                        if (emptyStateButton) (emptyStateButton.parentElement as HTMLElement).style.display = 'none';
                    }


                    const newPanelHtml = `
                        <div class="col panel-added-fade-in">
                            <a class="panel-card-link" href="/Organization/Dashboard?panelId=${panelId}">
                                <div class="card panel-interactive-card h-100">
                                    <div class="card-body d-flex flex-column">
                                        <h5 class="card-title panel-title mb-3">${panelTopic.value}</h5>
                                        <div class="panel-phases-container mt-auto pt-3">
                                            <div class="phase-item previous-phase">
                                                <small class="phase-label">Vorige</small>
                                                <span class="phase-name">-</span>
                                            </div>
                                            <div class="phase-item current-phase">
                                                <small class="phase-label">Huidige</small>
                                                <span class="phase-name"><strong>Recruitment</strong></span>
                                            </div>
                                            <div class="phase-item next-phase">
                                                <small class="phase-label">Volgende</small>
                                                <span class="phase-name">Informeren</span>
                                            </div>
                                        </div>
                                        <div class="text-end mt-3">
                                            <i class="fas fa-arrow-right text-primary"></i>
                                        </div>
                                    </div>
                                </div>
                            </a>
                        </div>`;

                    // Voeg de nieuwe kaart in *voor* de "Nieuw Panel Toevoegen" kaart placeholder
                    addPanelPlaceholderCol.insertAdjacentHTML('beforebegin', newPanelHtml);

                    if (createPanelBsModal) {
                        createPanelBsModal.hide();
                    }

                    // Reset het formulier en validatie
                    createPanelForm.reset();
                    resetValidation();

                } else {
                    console.error("PanelsList of addPanelPlaceholderCol niet gevonden in de DOM.");
                    // Toon eventueel een fallback foutmelding aan de gebruiker
                }
            } else {
                // Handel de situatie af waarin panelId niet wordt geretourneerd (fout bij aanmaken)
                console.error("Panel ID niet ontvangen na creatie.");
                // Toon een foutmelding in de modal of elders
            }
        } catch (error) {
            console.error("Fout bij het aanmaken van het panel:", error);
            // Toon een foutmelding aan de gebruiker, bijv. in de modal.
            // (Je zou hier een error message element in de modal kunnen vullen)
        }
    }
});

export interface CreatePanelDto {
    topic: string;
    objective: string;
    startDate: string;
    endDate: string;
}

function validateForm(): boolean {
    let isValid = true;
    resetValidation();

    if (!panelTopic.value.trim()) {
        panelTopic.classList.add("is-invalid");
        isValid = false;
    }

    if (!panelObjective.value.trim()) {
        panelObjective.classList.add("is-invalid");
        isValid = false;
    }

    const today = new Date();
    today.setHours(0, 0, 0, 0);

    const startDateValue = new Date(startDate.value);
    const endDateValue = new Date(endDate.value);

    if (!startDate.value) {
        startDate.classList.add("is-invalid");
        (startDate.nextElementSibling as HTMLElement).textContent = "Selecteer een startdatum.";
        isValid = false;
    } else if (startDateValue < today) {
        startDate.classList.add("is-invalid");
        (startDate.nextElementSibling as HTMLElement).textContent = "Startdatum kan niet in het verleden liggen.";
        isValid = false;
    }

    if (!endDate.value) {
        endDate.classList.add("is-invalid");
        (endDate.nextElementSibling as HTMLElement).textContent = "Selecteer een einddatum.";
        isValid = false;
    } else if (endDateValue <= startDateValue) {
        endDate.classList.add("is-invalid");
        (endDate.nextElementSibling as HTMLElement).textContent = "Einddatum moet na startdatum liggen.";
        isValid = false;
    }

    return isValid;
}

function resetValidation(): void {
    panelTopic.classList.remove("is-invalid");
    panelObjective.classList.remove("is-invalid");
    startDate.classList.remove("is-invalid");
    endDate.classList.remove("is-invalid");

    // Reset feedback messages
    const invalidFeedbackElements = createPanelForm.querySelectorAll('.invalid-feedback');
    invalidFeedbackElements.forEach(el => {
        // Herstel standaard feedback bericht indien nodig of maak leeg
        if (el.previousElementSibling?.id === 'panelTopic') el.textContent = "Vul alstublieft een onderwerp in.";
        if (el.previousElementSibling?.id === 'panelObjective') el.textContent = "Vul alstublieft een doelstelling in.";
        if (el.previousElementSibling?.id === 'startDate') el.textContent = "Selecteer een startdatum.";
        if (el.previousElementSibling?.id === 'endDate') el.textContent = "Selecteer een einddatum.";
    });
}