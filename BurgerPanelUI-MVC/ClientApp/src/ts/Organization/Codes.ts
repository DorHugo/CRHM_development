import {Modal} from "bootstrap";
import {RecruitmentViewModel} from "./QuestionGroup";
import {LotingDto} from "../Interfaces/IRecruitment";

export interface CodesViewModel {
    code: string;
    qrCode: number[];
}


const ToonQuestionGroup = document.getElementById("ToonQuestionGroup") as HTMLButtonElement;
let chosenQuestionGroup = document.getElementById("ChosenQuestionGroup") as HTMLSelectElement;
let ChosenPanel = document.getElementById("ChosenPanel") as HTMLSelectElement;
let CodesList = document.getElementById("CodesList") as HTMLElement;
let submitButton = document.getElementById("SubmitButton") as HTMLButtonElement;
let DownloadButton = document.getElementById("DownloadButton") as HTMLButtonElement;
let Codes: string[] = []
let questionGroupId :string = ""


async function GetCodes(currentPosition:number): Promise<string[]> {
    const response = await fetch(`/api/Organizations/GetNextTenCodes/${questionGroupId}`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(currentPosition)
    });
    let codes : string[] = await response.json();
    return codes
}
ChosenPanel.addEventListener("change", async (e) => {
    e.preventDefault();

    const selectedOption = ChosenPanel.options[ChosenPanel.selectedIndex];
    const recruitmentId = selectedOption.id;

    const response = await fetch(`/api/Organizations/GetQuestionGroups/${recruitmentId}`, {
        method: 'Get',
    })

    const questionGroups: LotingDto[] = await response.json();

    questionGroups.forEach((questionGroup) => {
        chosenQuestionGroup.insertAdjacentHTML("beforeend", `
        <option value="${questionGroup.lotingId}">${questionGroup.name}</option>
     `)
    })
    chosenQuestionGroup.disabled = false;
    submitButton.disabled = false;
    ToonQuestionGroup.disabled = false;
})
let currentSlide = 1;
let codesCount = 10;
submitButton.addEventListener("click", async (e) => {
    e.preventDefault()
    CodesList.innerHTML=`
                   <div class="d-flex justify-content-center">
                      <div class="spinner-border text-primary" role="status">
                            <span class="visually-hidden">Loading...</span>
                        </div>
                    </div>
                `;
    const selectedOption = chosenQuestionGroup.options[chosenQuestionGroup.selectedIndex];
    questionGroupId = selectedOption.value;

    Codes = await GetCodes(0);
    
    currentSlide = 1;
    codesCount = 9;
    CodesList.innerHTML='';

    Codes.forEach((code) => {
        CodesList.insertAdjacentHTML("beforeend", `
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${code}</span>
            </div>
        `)
    })
    next.disabled = false;
})


let next = document.getElementById("next") as HTMLButtonElement;
let prev = document.getElementById("prev") as HTMLButtonElement;


next.addEventListener("click", async (e) => {
    e.preventDefault()
    
        
    codesCount++;
    let codes = await GetCodes(codesCount);
    CodesList.innerHTML='';
    currentSlide++;
    codesCount = 9+codesCount;
    codes.forEach((code) => {
        CodesList.insertAdjacentHTML("beforeend", `
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${code}</span>
            </div>
        `)
    })
    if(currentSlide == 2) {
        prev.disabled = false;
    }
})

prev.addEventListener("click", async (e) => {
    e.preventDefault()
    codesCount--;
    let codes = await GetCodes(-codesCount);
    CodesList.innerHTML='';
    currentSlide--;
    codesCount = codesCount-9;
    codes.forEach((code) => {
        CodesList.insertAdjacentHTML("beforeend", `
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${code}</span>
            </div>
        `)
    })
    if(currentSlide == 1) {
        prev.disabled = true;
    }
})
DownloadButton.addEventListener("click", async (e) => {
    e.preventDefault();
    window.location.href = `/api/Organizations/DownloadCSVCodes/${chosenQuestionGroup.value}`;
    
});
ToonQuestionGroup.addEventListener("click", async () => {
    const response = await fetch(`/api/Organizations/GetQuestionGroupInformation/${chosenQuestionGroup.value}`, {
        method: "GET",
    });
    const body: RecruitmentViewModel[] = await response.json();

    let modalBody = document.getElementById(`modalContent`) as HTMLDivElement;

    modalBody.innerHTML = `
             <div class="card">
                 <div class="card-body">
                    <ul class="list-group list-group-flush">
                      ${body.map(question => `
                      <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(question.defaultQuestions ?? []).map(q => q.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(question.defaultQuestions ?? []).map(q => (q.optionIds ?? []).map(o => o.text))}</span>
                      </li>
                     `).join('')}
                    </ul>
                </div>
             </div>
        `;
    const modal = new Modal(document.getElementById('questionGroupModal')!);
    modal.show();
})