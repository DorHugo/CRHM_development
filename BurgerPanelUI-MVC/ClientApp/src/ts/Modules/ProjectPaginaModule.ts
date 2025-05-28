import {GetRequest} from "./RestApi";

export async function loadTimelinePartial(panelId:string) {
    const html = await GetRequest(`/api/Homes/GetTimeLine/${panelId}`)

    const tijdlijnSection = document.querySelector('#tijdlijn') as HTMLElement;
    tijdlijnSection.innerHTML = html;
    tijdlijnSection.classList.add('show', 'active');
}

export async function loadDocumentsPartial(panelId:string) {
    const html :string = await GetRequest(`/api/Homes/GetDocuments/${panelId}`)

    const DocumentsSection = document.querySelector('#documenten') as HTMLElement;
    DocumentsSection.innerHTML = html;
    DocumentsSection.classList.add('show', 'active');
}

export async function loadResultsPartial(panelId:string) {
    const html = await GetRequest(`/api/Homes/GetResults/${panelId}`)
    
    const ResultsSection = document.querySelector('#resultaten') as HTMLElement;
    ResultsSection.innerHTML = html;
    ResultsSection.classList.add('show', 'active');
}

export async function loadAankondigenPartial(panelId:string) {
    const html = await GetRequest(`/api/Homes/GetAnnouncements/${panelId}`)

    const tijdlijnSection = document.querySelector('#nieuws') as HTMLElement;
    tijdlijnSection.innerHTML = html;
    tijdlijnSection.classList.add('show', 'active');
}