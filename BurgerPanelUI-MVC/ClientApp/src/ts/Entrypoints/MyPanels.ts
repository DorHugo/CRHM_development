import {PostRequestWithBody} from "../Modules/RestApi";
import '../../scss/MyPanels.scss'

const panelTopic = document.getElementById("panelTopic") as HTMLInputElement;
const panelObjective = document.getElementById("panelObjective") as HTMLInputElement;
const startDate = document.getElementById("startDate") as HTMLInputElement;
const endDate = document.getElementById("endDate") as HTMLInputElement;
const addPanelButton = document.getElementById("submitPanel") as HTMLButtonElement;

const PanelList = document.getElementById("PanelsList") as HTMLDivElement;


addPanelButton.addEventListener("click", async (e) => {
    e.preventDefault();

    if (validateForm()) {
        const newPanel: CreatePanelDto = {
            topic: panelTopic.value,
            objective: panelObjective.value,
            startDate: startDate.value,
            endDate: endDate.value,
        }

        const panelId: string = await PostRequestWithBody(`/api/PanelManagement/CreatePanel`, newPanel, true)

        PanelList.insertAdjacentHTML("beforeend", `
        <div class="col">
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
                </div>
        `)
    }
})

export interface CreatePanelDto {
    topic: string;
    objective: string;
    startDate: string;
    endDate: string;
}


function validateForm() {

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
        startDate.nextElementSibling!.textContent = "Selecteer een startdatum.";
        isValid = false;
    } else if (startDateValue < today) {
        startDate.classList.add("is-invalid");
        startDate.nextElementSibling!.textContent = "Startdatum kan niet in het verleden liggen.";
        isValid = false;
    }
    if (!endDate.value) {
        endDate.classList.add("is-invalid");
        endDate.nextElementSibling!.textContent = "Selecteer een einddatum.";
        isValid = false;
    } else if (endDateValue <= startDateValue) {
        endDate.classList.add("is-invalid");
        endDate.nextElementSibling!.textContent = "Einddatum moet na startdatum liggen.";
        isValid = false;
    }

    return isValid;
}

function resetValidation() {
    panelTopic.classList.remove("is-invalid");
    panelObjective.classList.remove("is-invalid");
    startDate.classList.remove("is-invalid");
    endDate.classList.remove("is-invalid");
}

