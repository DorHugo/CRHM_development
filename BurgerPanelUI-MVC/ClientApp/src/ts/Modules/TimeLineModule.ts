import {GetRequest} from "./RestApi";
import {fillSelectWithOptions} from "./LotingModule";

export async function laadInFaciliteiten(selectElement: HTMLSelectElement) {
    const PanelId = document.getElementById("PanelId") as HTMLInputElement;

    const faciliteiten: BindingTimeLineDto[] = await GetRequest(`/api/PanelManagement/GetFacilitations/${PanelId.value}`);
    selectElement.innerHTML = '';

    faciliteiten.forEach(f => {
        fillSelectWithOptions({value: f.selectId, text: f.selectName}, selectElement)
    })
    selectElement.disabled = false;
}

export async function laadInVerslag(selectElement: HTMLSelectElement) {
    const PanelId = document.getElementById("PanelId") as HTMLInputElement;

    const documenten: BindingTimeLineDto[] = await GetRequest(`/api/PanelManagement/GetDocumenten/${PanelId.value}`);

    selectElement.innerHTML = '';
    documenten.forEach(d => {
        fillSelectWithOptions({value: d.selectId, text: d.selectName}, selectElement)
    })
    selectElement.disabled = false;

}


export async function laadInFasen(selectElement: HTMLSelectElement) {
    const PanelId = document.getElementById("PanelId") as HTMLInputElement;
    selectElement.innerHTML = '';

    const Fasen: BindingTimeLineDto[] = await GetRequest(`/api/PanelManagement/GetPhases/${PanelId.value}`);

    Fasen.forEach(f => {
        fillSelectWithOptions({value: f.selectId, text: f.selectName}, selectElement)
    })
    selectElement.disabled = false;
}

interface BindingTimeLineDto {
    selectId: string;
    selectName: string;
}