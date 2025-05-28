import {addNewAnnouncement} from "../../Modules/AnnouncementModule";
import "../../../scss/Announcements.scss"

const newAnnoucementButton = document.getElementById("newAnnoucementButton");

if (newAnnoucementButton) {
    newAnnoucementButton.addEventListener("click", async (e) => {
        e.preventDefault();
        await addNewAnnouncement()
    })
}
