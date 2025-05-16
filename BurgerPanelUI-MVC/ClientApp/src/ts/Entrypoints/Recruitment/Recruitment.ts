import {
    addDeleteButtonToExisting,
    addDeleteQuestionGroup,
    addPercentageChangeTOexisting,
    addQuestionGroup,
    addQuestionGroupInfoToExisting,
    resetQuestionGroup,
    startRecruitment,
    updateGemeenteEnGroteRecruitment
} from "../../Modules/RecruitmentModule";

import {addOptionToList, submitQuestion} from "../../Modules/Questions";
import {GetRecruitmentId} from "../../Modules/IdModules";
import {CheckIfGemeenteExist, loadAllGegevens} from "../../Modules/ProvincieInvoiceStadAntwerpen";
import {GetRequest} from "../../Modules/RestApi";

const TenantId = document.getElementById("TenantId") as HTMLInputElement;

const Gemeente = document.getElementById("Gemeente") as HTMLInputElement;
const AantalDeelnemers = document.getElementById("AantalDeelnemers") as HTMLInputElement;
const GemeenteEnSize = document.getElementById("GemeenteEnSize") as HTMLInputElement;

GemeenteEnSize.addEventListener("click", async (e) => {
    e.preventDefault();
    await updateGemeenteEnGroteRecruitment(Gemeente.value,Number(AantalDeelnemers.value),TenantId.value);
    let gemeenteCode:string = await CheckIfGemeenteExist(Gemeente.value)
    if(gemeenteCode != null && gemeenteCode != ""){
        await loadAllGegevens(gemeenteCode)
    }
})

const PercentageQuestionGroup = document.getElementById("PercentageQuestionGroup") as HTMLInputElement;
const NaamQuestionGroup = document.getElementById("NaamQuestionGroup") as HTMLInputElement;
const addQuestionGroupButton = document.getElementById("addQuestionGroup") as HTMLInputElement;
const QuestionGroups = document.getElementById("QuestionGroups") as HTMLElement;

addQuestionGroupButton.addEventListener("click", async (e) => {
    e.preventDefault();
    
    let id:string = await addQuestionGroup(NaamQuestionGroup.value,Number(PercentageQuestionGroup.value),Number(AantalDeelnemers.value),QuestionGroups)
    await resetQuestionGroup(NaamQuestionGroup,PercentageQuestionGroup)
})

//options
const addOptionBtn = document.getElementById("addOptionBtn") as HTMLButtonElement;
const optionInput = document.getElementById("optionInput") as HTMLInputElement;
const optionsContainer = document.getElementById('optionsContainer') as HTMLDivElement;

//questions 
const addQuestion = document.getElementById("addQuestion") as HTMLButtonElement;
const questionInput = document.getElementById("questionInput") as HTMLInputElement;
const questionList = document.getElementById("questionList") as HTMLInputElement;

addOptionBtn.addEventListener("click", async (e) => {
    e.preventDefault();

    await addOptionToList(optionInput.value,optionsContainer)
    optionInput.value = "";
})

addQuestion.addEventListener("click", async (e) => {
    e.preventDefault();

    await submitQuestion(questionInput.value,`/${TenantId.value}/api/Organizations/AddExtraQuestion/${GetRecruitmentId()}`,
        questionList,optionsContainer,`/${TenantId.value}/api/Organizations/DeleteExtraQuestion`)

    optionInput.value = "";
    questionInput.value = "";
})

const SubmitRecruitment = document.getElementById("SubmitRecruitment") as HTMLButtonElement;

SubmitRecruitment.addEventListener("click", async (e) => {
    await startRecruitment(Gemeente.value,Number(AantalDeelnemers.value));
})

const listForPercentage = document.querySelectorAll(".percentageGroups") as NodeListOf<HTMLInputElement>;
addPercentageChangeTOexisting(listForPercentage,Number(AantalDeelnemers.value))

const listOfDelete = document.querySelectorAll(".deleteQuestionGroup") as NodeListOf<HTMLButtonElement>;

addDeleteQuestionGroup(listOfDelete)

addDeleteButtonToExisting(`/${TenantId.value}/api/Organizations/DeleteExtraQuestion`)
addQuestionGroupInfoToExisting()

const optionsPlaceholder = optionsContainer.querySelector('.options-placeholder') as HTMLElement;

if(addOptionBtn && optionInput && optionsContainer && optionsPlaceholder) {
    const observer = new MutationObserver(function(mutations) {
        if (Array.from(optionsContainer.children).some(child => child !== optionsPlaceholder)) {
            optionsPlaceholder.style.display = 'none';
        } else {
            optionsPlaceholder.style.display = 'block';
        }
    });
    observer.observe(optionsContainer, { childList: true });
}











