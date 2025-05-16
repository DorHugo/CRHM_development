import {
    insertLoadingCircle,
    loadQuestionGroups,
    showNextOrPreviousTenCode,
    showQuestionGroupInfo
} from "../../Modules/CodesModule";

let InfoButton = document.getElementById("InfoButton") as HTMLButtonElement;
let questionGroupSelect = document.getElementById("ChosenQuestionGroup") as HTMLSelectElement;

let PanelSelect = document.getElementById("ChosenPanel") as HTMLSelectElement;
let CodesList = document.getElementById("CodesList") as HTMLElement;

let next = document.getElementById("next") as HTMLButtonElement;
let prev = document.getElementById("prev") as HTMLButtonElement;

let DownloadButton = document.getElementById("DownloadButton") as HTMLButtonElement;
let currentCodes:number=0;

PanelSelect.addEventListener("change", async (e) => {
    e.preventDefault();
    
    await loadQuestionGroups(PanelSelect,questionGroupSelect);
    questionGroupSelect.disabled = false;
})

questionGroupSelect.addEventListener("change", async (e) => {
    e.preventDefault();
    
    currentCodes = 0;
    await insertLoadingCircle(CodesList)
    await showNextOrPreviousTenCode(questionGroupSelect,currentCodes,CodesList)
    
    InfoButton.disabled = false;
    next.disabled = false;
    prev.disabled = true;
    DownloadButton.disabled = false;
})

InfoButton.addEventListener("click", async (e) => {
    e.preventDefault();
    
    await showQuestionGroupInfo(questionGroupSelect.value);
})

DownloadButton.addEventListener("click", async (e) => {
    e.preventDefault();
    window.location.href = `/api/Organizations/DownloadCSVCodes/${questionGroupSelect.value}`;

});

next.addEventListener("click", async (e) => {
    e.preventDefault();
    
    currentCodes+=10;
    await insertLoadingCircle(CodesList)
    await showNextOrPreviousTenCode(questionGroupSelect,currentCodes,CodesList)
    
    prev.disabled = false
})

prev.addEventListener("click", async (e) => {
    e.preventDefault();

    currentCodes-=10;
    if(currentCodes-10<0){
        prev.disabled = true;
    }
    
    await insertLoadingCircle(CodesList)
    await showNextOrPreviousTenCode(questionGroupSelect,currentCodes,CodesList)
})