import {PostRequestWithBody} from "../../Modules/RestApi";

const newAnnoucementButton = document.getElementById("newAnnoucementButton");

if (newAnnoucementButton) {
    newAnnoucementButton.addEventListener("click",async (e) => {
        e.preventDefault();
        
        const title = document.getElementById("newAnnoucementTitle") as HTMLInputElement;
        const description = document.getElementById("newAnnoucementDescription")as HTMLTextAreaElement;
        const panelId = document.getElementById("PanelId")as HTMLInputElement;
        

        
        let newAnnouncement:Announcement = {
            Title:title.value,
            Description:description.value,
            PanelId:panelId.value,
        }
        
        await PostRequestWithBody(`/api/Organizations/CreateAnnouncement`,newAnnouncement,false)
        
        const PostList = document.getElementById("announcements") as HTMLDivElement;
        
        PostList.insertAdjacentHTML(`beforeend`,
             ` <div class="announcement-card">
                <h3 class="announcement-title">${title.value}</h3>
                <p class="announcement-message">${description.value}</p>
                <p class="announcement-date">${Date.now()}</p>
            </div>`)
    })
}

interface Announcement {
    Title: string;
    Description: string;
    PanelId: string;
}