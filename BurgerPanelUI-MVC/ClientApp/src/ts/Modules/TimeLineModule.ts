import {GetRequest, PostRequestWithBody} from "./RestApi";
import {fillSelectWithOptions} from "./LotingModule";
import {BindingTimeLineDto, ITimeLineDto} from "../Interfaces/IInformationProject"
import {Modal} from "bootstrap";

export async function addNewTimeLine(title:HTMLInputElement,datum:HTMLInputElement,context:HTMLInputElement,teVerbindenId:HTMLSelectElement,gekozenVerbinding:HTMLSelectElement) {
    const timeLineErrors = await validateTimeLine(title,datum,context,teVerbindenId,gekozenVerbinding);
    const PanelId = document.getElementById("PanelId") as HTMLInputElement;

    if(timeLineErrors.length == 0) {
        const newTimeLine: ITimeLineDto = {
            title: title.value,
            context: context.value,
            postTime: datum.valueAsDate!,
            bindingId: teVerbindenId.value,
            bindingName: gekozenVerbinding.value,
        }
        await PostRequestWithBody(`/api/Organizations/AddTimeLine/${PanelId.value}`, newTimeLine, false);
        
        //ik reload omdat het zelf toevoegen heel ingewikkeld zou worden met document name ophalen en veel meer
        window.location.reload();
    }else {
        const errorContainer = document.getElementById('recruitmentErrors');
        if (!errorContainer) {
            const newErrorContainer = document.createElement('div');
            newErrorContainer.id = 'recruitmentErrors';
            newErrorContainer.className = 'alert alert-danger mt-3';
            document.querySelector('.text-end.mt-4.pt-3')?.insertAdjacentElement('beforebegin', newErrorContainer);
        }

        const visibleContainer = errorContainer || document.getElementById('recruitmentErrors');
        if (visibleContainer) {
            visibleContainer.classList.remove('d-none');
            visibleContainer.innerHTML = `
                <h5 class="alert-heading">Oeps! Er zijn problemen gevonden:</h5>
                <ul class="mb-0">
                    ${timeLineErrors    .map(error => `<li>${error}</li>`).join('')}
                </ul>
            `;
        }

        visibleContainer?.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
        return;
    }
}
export async function validateTimeLine(title:HTMLInputElement,datum:HTMLInputElement,context:HTMLInputElement,teVerbindenId:HTMLSelectElement,gekozenVerbinding:HTMLSelectElement) :Promise<string[]> {
    const timeLineErrors: string[] = []

    if(title == null || title.value == "")
        timeLineErrors.push("Title is required");

    if(datum == null || datum.valueAsDate == null)
        timeLineErrors.push("Datum is required");
    
    if(context == null || context.value == "")
        timeLineErrors.push("Inhoud is required");

    if(teVerbindenId == null || teVerbindenId.value == null || teVerbindenId.value == "")
        timeLineErrors.push("Koppeling is required");

    if(gekozenVerbinding == null || gekozenVerbinding.value == null || gekozenVerbinding.value == "")
        timeLineErrors.push("Selectie is required");
    
    return timeLineErrors
}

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

