import {CreatePanelDto} from "./MyPanels"
import {GetRequest, PostRequestWithBody} from "../Modules/RestApi";
import '../../scss/PanelDashboard.scss'

const panelTopic = document.getElementById("panelTopic") as HTMLInputElement;
const panelObjective = document.getElementById("panelObjective") as HTMLInputElement;
const startDate = document.getElementById("startDate") as HTMLInputElement;
const endDate = document.getElementById("endDate") as HTMLInputElement;
const savePanel = document.getElementById("submitPanel") as HTMLButtonElement;

const openModalButton = document.getElementById("openModal") as HTMLButtonElement;


openModalButton.addEventListener("click", async (e) => {
    e.preventDefault();
    const PanelId = document.getElementById("PanelId") as HTMLInputElement;

    const panel: CreatePanelDto = await GetRequest(`/api/PanelManagement/GetPanel/${PanelId.value}`)

    panelTopic.value = panel.topic;
    panelObjective.value = panel.objective
    startDate.value = panel.startDate
    endDate.value = panel.endDate
})

savePanel.addEventListener("click", async (e) => {
    e.preventDefault();
    const PanelId = document.getElementById("PanelId") as HTMLInputElement;

    const UpdatedPanel: CreatePanelDto = {
        topic: panelTopic.value,
        objective: panelObjective.value,
        startDate: startDate.value,
        endDate: endDate.value,
    }

    await PostRequestWithBody(`/api/PanelManagement/UpdatePanel/${PanelId.value}`, UpdatedPanel, false);

})
