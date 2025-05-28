import {addNewTimeLine, laadInFaciliteiten, laadInFasen, laadInVerslag} from "../../Modules/TimeLineModule";
import "../../../scss/TimeLine.scss"

const makeNewTimeLine = document.getElementById("createPost") as HTMLButtonElement;

const title = document.getElementById("newItemTitle") as HTMLInputElement;
const datum = document.getElementById("newItemDate") as HTMLInputElement;
const context = document.getElementById("newItemContent") as HTMLInputElement;

const teVerbindenId = document.getElementById("teVerbindenId") as HTMLSelectElement;

makeNewTimeLine.addEventListener("click", async (e) => {
    e.preventDefault();
    await addNewTimeLine(title, datum, context, teVerbindenId, gekozenVerbinding)
})

const gekozenVerbinding = document.getElementById("gekozenVerbinding") as HTMLSelectElement;

gekozenVerbinding.addEventListener("change", async (e) => {
    e.preventDefault();

    if (gekozenVerbinding) {
        switch (gekozenVerbinding.value) {
            case "Faciliteiten":
                await laadInFaciliteiten(teVerbindenId);
                break;
            case "Verslag":
                await laadInVerslag(teVerbindenId);
                break;
            case "fasen":
                await laadInFasen(teVerbindenId);
                break;
            default:
                "kies een goeden hoer"
        }
    }
})
