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
import {CheckIfGemeenteExist, GetGroteGemeente} from "../../Modules/ProvincieInvoiceStadAntwerpen";

const TenantId = document.getElementById("TenantId") as HTMLInputElement;


//#region Gemeente, Gemeente Grote en Aantal deelnemers
const Gemeente = document.getElementById("Gemeente") as HTMLInputElement;
const AantalDeelnemers = document.getElementById("AantalDeelnemers") as HTMLInputElement;
const GemeenteEnSize = document.getElementById("GemeenteEnSize") as HTMLInputElement;
const gemeenteErrorDiv = document.getElementById('gemeenteError') as HTMLDivElement;
const aantalDeelnemersError = document.getElementById("AantalDeelnemerError") as HTMLDivElement;

GemeenteEnSize.addEventListener("click", async (e) => {
    e.preventDefault();
    let gemeenteCode:string = await CheckIfGemeenteExist(Gemeente.value)
    if(gemeenteCode != null && gemeenteCode != ""){
        Gemeente.classList.remove('is-invalid');
        Gemeente.classList.add('is-valid');
        gemeenteErrorDiv.textContent = '';
        
        if(await GetGroteGemeente(gemeenteCode) < Number(AantalDeelnemers.value)){
            AantalDeelnemers.classList.remove('is-valid');
            AantalDeelnemers.classList.add('is-invalid');
            aantalDeelnemersError.textContent = 'Je kan niet meer mensen loten dan de grote van de gemeente!';

            AantalDeelnemers.scrollIntoView({ behavior: 'smooth', block: 'center' });

            AantalDeelnemers.focus()
        }else{
            AantalDeelnemers.classList.remove('is-invalid');
            AantalDeelnemers.classList.add('is-valid');
            aantalDeelnemersError.textContent = '';
            await updateGemeenteEnGroteRecruitment(Gemeente.value.trim(),Number(AantalDeelnemers.value));   
        }
    }
    else
    {
        Gemeente.classList.remove('is-valid');
        Gemeente.classList.add('is-invalid');
        gemeenteErrorDiv.textContent = 'Gemeente niet gevonden!';

        Gemeente.scrollIntoView({ behavior: 'smooth', block: 'center' });

        Gemeente.focus()
    }
})
//#endregion

//#region QuestionGroup toevoegen
const PercentageQuestionGroup = document.getElementById("PercentageQuestionGroup") as HTMLInputElement;
const NaamQuestionGroup = document.getElementById("NaamQuestionGroup") as HTMLInputElement;
const addQuestionGroupButton = document.getElementById("addQuestionGroup") as HTMLInputElement;
const QuestionGroups = document.getElementById("QuestionGroups") as HTMLElement;
const PercentageQuestionGroupError = document.getElementById("PercentageQuestionGroupError") as HTMLInputElement;
const NaamQuestionGroupError = document.getElementById("NaamQuestionGroupError") as HTMLInputElement;

addQuestionGroupButton.addEventListener("click", async (e) => {
    e.preventDefault();
    console.log((NaamQuestionGroup.value.length));
    if(NaamQuestionGroup.value.length > 0){
        NaamQuestionGroup.classList.remove('is-invalid');
        NaamQuestionGroup.classList.add('is-valid');
        NaamQuestionGroupError.textContent = '';
        if(PercentageQuestionGroup.value.length < 0 || Number.isNaN(PercentageQuestionGroup.value) || Number(PercentageQuestionGroup.value)>100) {
            PercentageQuestionGroup.classList.remove('is-valid');
            PercentageQuestionGroup.classList.add('is-invalid');
            PercentageQuestionGroupError.textContent = 'Voor een geldig aantal in!';
            PercentageQuestionGroup.scrollIntoView({ behavior: 'smooth', block: 'center' });
            PercentageQuestionGroup.focus()
        }else{
            PercentageQuestionGroup.classList.remove('is-invalid');
            PercentageQuestionGroup.classList.add('is-valid');
            PercentageQuestionGroupError.textContent = '';
            let id: string = await addQuestionGroup(NaamQuestionGroup.value, Number(PercentageQuestionGroup.value), Number(AantalDeelnemers.value), QuestionGroups)
            await resetQuestionGroup(NaamQuestionGroup, PercentageQuestionGroup)
        }
    }
    else
    {
        NaamQuestionGroup.classList.remove('is-valid');
        NaamQuestionGroup.classList.add('is-invalid');
        NaamQuestionGroupError.textContent = 'Je moet een naam invullen!';
        NaamQuestionGroup.scrollIntoView({ behavior: 'smooth', block: 'center' });
        NaamQuestionGroup.focus()
    }
})
//#endregion

//#region ExtraQuestions beheer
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
//#endregion


const SubmitRecruitment = document.getElementById("SubmitRecruitment") as HTMLButtonElement;

SubmitRecruitment.addEventListener("click", async (e) => {
    e.preventDefault()
    await startRecruitment(Gemeente.value,Number(AantalDeelnemers.value));
})

const listForPercentage = document.querySelectorAll(".percentageGroups") as NodeListOf<HTMLInputElement>;
addPercentageChangeTOexisting(listForPercentage,Number(AantalDeelnemers.value))

const listOfDelete = document.querySelectorAll(".deleteQuestionGroup") as NodeListOf<HTMLButtonElement>;

addDeleteQuestionGroup(listOfDelete)

addDeleteButtonToExisting(`/api/Organizations/DeleteExtraQuestion`)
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











