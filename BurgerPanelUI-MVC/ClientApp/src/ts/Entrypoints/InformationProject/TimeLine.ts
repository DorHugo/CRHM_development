import {PostRequest, PostRequestWithBody} from "../../Modules/RestApi";
import {laadInFaciliteiten, laadInFasen, laadInVerslag} from "../../Modules/TimeLineModule";

const makeNewTimeLine = document.getElementById("createPost") as HTMLButtonElement;

const title = document.getElementById("newItemTitle") as HTMLInputElement;
const datum = document.getElementById("newItemDate") as HTMLInputElement;
const context = document.getElementById("newItemContent") as HTMLInputElement;

const mainTimeline = document.getElementById("timeline") as HTMLDivElement;

const timeline = document.getElementById('timeline') as HTMLDivElement;
const teVerbindenId = document.getElementById("teVerbindenId") as HTMLSelectElement;

makeNewTimeLine.addEventListener("click", async (e) => {
    e.preventDefault();

    const lastItem = timeline.lastElementChild as HTMLDivElement;
    const PanelId = document.getElementById("PanelId") as HTMLInputElement;
        const date = datum.valueAsDate as Date
       
        const newTimeLine: ITimeLineDto = {
            title: title.value,
            context: context.value,
            postTime: date,
bindingId: teVerbindenId.value              ,
            bindingName: gekozenVerbinding.value,
        }
        console.log(PanelId.value);
        await PostRequestWithBody(`/api/Organizations/AddTimeLine/${PanelId.value}`, newTimeLine,false);
        
        //TODO verander naar invoeging idpv reloaden
       // window.location.reload();
    
})

const gekozenVerbinding = document.getElementById("gekozenVerbinding") as HTMLSelectElement;

gekozenVerbinding.addEventListener("change", async (e) => {
    e.preventDefault();

    switch (gekozenVerbinding.value) {
        case "Faciliteiten": await laadInFaciliteiten(teVerbindenId); break;
        case "Verslag": await laadInVerslag(teVerbindenId); break;
        case "fasen": await laadInFasen(teVerbindenId); break;
    }
})


export interface ITimeLineDto {
    title: string;
    context: string;
    postTime: Date;
    bindingId: string;
    bindingName: string;
}