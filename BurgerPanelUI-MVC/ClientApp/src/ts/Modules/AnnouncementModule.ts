import {PostRequestWithBody} from "./RestApi";
import {Modal} from "bootstrap";
import {Announcement} from "../Interfaces/IInformationProject";

export async function addNewAnnouncement(){
    const title = document.getElementById("newAnnoucementTitle") as HTMLInputElement;
    const description = document.getElementById("newAnnoucementDescription") as HTMLTextAreaElement;
    const panelId = document.getElementById("PanelId") as HTMLInputElement;
    
    const announcementErrors :string[] = await announcementValidation(title, description);
    
    if (announcementErrors.length == 0) {
        let newAnnouncement: Announcement = {
            Title: title.value,
            Description: description.value,
            PanelId: panelId.value,
        }

        await PostRequestWithBody(`/api/Organizations/CreateAnnouncement`, newAnnouncement, false)
        await showAnnouncement(title.value, description.value);
        
        const modalElement = document.getElementById('announcementModal')!;
        const modal = Modal.getOrCreateInstance(modalElement);
        modal.hide();
    }else{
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
                    ${announcementErrors    .map(error => `<li>${error}</li>`).join('')}
                </ul>
            `;
        }

        visibleContainer?.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
        return;
    }
}

export async function announcementValidation(title:HTMLInputElement,description:HTMLTextAreaElement) :Promise<string[]> {
    const announcementErrors :string[] = []
    if(title.value == null || title.value == '')
        announcementErrors.push("Please enter a valid title");

    if(description.value == null || description.value == '')
        announcementErrors.push("Please enter a valid description");
    
    return announcementErrors;
}

export async function showAnnouncement(title: string, description: string): Promise<void> {
    const postList = document.getElementById("PostList") as HTMLDivElement;

    if (!postList) return;

    const newAnnouncementDiv = document.createElement('div');
    newAnnouncementDiv.className = 'announcement-card';
    
    const now = new Date();
    const formattedDate = now.toLocaleDateString('nl-BE', {
        day: '2-digit',
        month: 'short',
        year: 'numeric'
    }); 

    newAnnouncementDiv.innerHTML = `
        <h3 class="announcement-title">${title}</h3>
        <p class="announcement-message">${description}</p>
        <p class="announcement-date">${formattedDate}</p>
    `;
    postList.insertBefore(newAnnouncementDiv, postList.lastElementChild);
}
