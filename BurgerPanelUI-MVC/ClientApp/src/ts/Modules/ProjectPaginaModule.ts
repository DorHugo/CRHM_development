import {ProjectDto} from "../Interfaces/IInformationProject";
import {GetPanelId} from "./IdModules";
import {PostRequestWithBody} from "./RestApi";

export async function changeText(text: string | null, elementText: HTMLElement) {
    if (text == null)
        return;

    elementText.innerHTML = text;
}

export async function saveText(title: string | null, description: string) {
    if (title == null)
        return;

    let projectDto: ProjectDto = {
        panelId: GetPanelId(),
        title: title,
        description: description,
    }

    await PostRequestWithBody(`/api/Organizations/UpdateProjectPagine`, projectDto, false)
}


export async function changeButtonsVisibility(buttons: HTMLElement[]) {
    buttons.forEach(button => {
        button.hidden = !button.hidden;
    })
}

export async function getSelectedText(element: HTMLTextAreaElement) {
    let begingSelect = element.selectionStart
    let eindSelect = element.selectionEnd

    return element.value.substring(begingSelect, eindSelect);
}

export async function setTextSlant(element: HTMLTextAreaElement) {
    let selectedText = await getSelectedText(element)
    if (selectedText) {
        element.value = element.value.substring(0, element.selectionStart) +
            '<em>' + selectedText + '</em>' +
            element.value.substring(element.selectionEnd);
    }
}

export async function setTextBold(element: HTMLTextAreaElement) {
    let selectedText = await getSelectedText(element)
    if (selectedText) {
        element.value = element.value.substring(0, element.selectionStart) +
            '<strong>' + selectedText + '</strong>' +
            element.value.substring(element.selectionEnd);
    }
}

export async function setTextUnderLined(element: HTMLTextAreaElement) {
    let selectedText = await getSelectedText(element)
    if (selectedText) {
        element.value = element.value.substring(0, element.selectionStart) +
            '<u>' + selectedText + '</u>' +
            element.value.substring(element.selectionEnd);
    }
}