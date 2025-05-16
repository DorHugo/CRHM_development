import {createNewPanel} from "../Modules/PanelManagementModule";

const Topic = document.getElementById("PanelTopic") as HTMLInputElement;
const organizationId = document.getElementById("OrganizationId") as HTMLInputElement;
const bodyTable = document.getElementById("BodyTable") as HTMLTableElement;
const toevoegen = document.getElementById("addPanelButton") as HTMLButtonElement;

toevoegen.addEventListener("click", async (event) => {
    event.preventDefault();

    await createNewPanel(Topic.value, organizationId.value, bodyTable)
})