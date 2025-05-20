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
    let newPosition
    if (lastItem) {
        const hasLeftClass = lastItem.classList.contains('left-5');
        newPosition = hasLeftClass ? 'right-5' : 'left-5';
    }else{
         newPosition = 'right-5';
    }
        const date = datum.valueAsDate as Date
        mainTimeline.insertAdjacentHTML("beforeend", `
         <div class="timeline-5 ${newPosition}">
            <div class="card">
              <div class="card-body p-4">
                <h5>${title.value}</h5>
                <span class="small text-muted"><i class="fas fa-clock me-1"></i>${date.toLocaleDateString('nl-NL', {
            day: 'numeric',
            month: 'long',
            year: 'numeric'
        })}</span>
                <p class="mt-2 mb-0">${context.value}</p>
              </div>
            </div>
          </div>
        `)
        console.log(teVerbindenId.value)
        const newTimeLine: ITimeLineDto = {
            title: title.value,
            context: context.value,
            postTime: date,
bindingId: teVerbindenId.value              ,
            bindingName: gekozenVerbinding.value,
        }
        console.log(PanelId.value);
        await PostRequestWithBody(`/api/Organizations/AddTimeLine/${PanelId.value}`, newTimeLine);
    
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