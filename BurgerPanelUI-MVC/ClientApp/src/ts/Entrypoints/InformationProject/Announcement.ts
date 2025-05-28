import {addNewAnnouncement} from "../../Modules/AnnouncementModule";

const newAnnoucementButton = document.getElementById("newAnnoucementButton");

if (newAnnoucementButton) {
    newAnnoucementButton.addEventListener("click", async (e) => {
        e.preventDefault();
        await addNewAnnouncement()
    })
}
