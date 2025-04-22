import {LotingDto} from "../Loting";

export interface CodesViewModel {
    code: string;
    qrCode: number[];
}

let chosenQuestionGroup = document.getElementById("ChosenQuestionGroup") as HTMLSelectElement;
let ChosenPanel = document.getElementById("ChosenPanel") as HTMLSelectElement;
let CodesList = document.getElementById("CodesList") as HTMLElement;
let submitButton = document.getElementById("SubmitButton") as HTMLButtonElement;
let Codes: CodesViewModel[] = []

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
        <option id="${questionGroup.lotingId}">${questionGroup.name}</option>
     `)
    })
    chosenQuestionGroup.disabled = false;
    submitButton.disabled = false;
})
let currentSlide = 1;
let codesCount = 15;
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
    const questionGroupId = selectedOption.id;

    const response = await fetch(`/api/Organizations/GetCodes/${questionGroupId}`, {
        method: 'Get',
    })

    
    Codes = await response.json();
    
    let firstFifteen=Codes.slice(0,10)
    currentSlide = 1;
    codesCount = 9;
    CodesList.innerHTML='';
    
    firstFifteen.forEach((code) => {
        CodesList.insertAdjacentHTML("beforeend", `
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${code.code}</span>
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
    let nextFifteen = Codes.slice(codesCount,(codesCount+9))
    CodesList.innerHTML='';
    currentSlide++;
    codesCount = 9+codesCount;
    nextFifteen.forEach((code) => {
        CodesList.insertAdjacentHTML("beforeend", `
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${code.code}</span>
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
    let nextFifteen = Codes.slice((codesCount-19),codesCount)
    CodesList.innerHTML='';
    currentSlide--;
    codesCount = codesCount-19;
    nextFifteen.forEach((code) => {
        CodesList.insertAdjacentHTML("beforeend", `
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${code.code}</span>
            </div>
        `)
    })
    
    if(currentSlide == 1) {
        prev.disabled = true;
    }
})
