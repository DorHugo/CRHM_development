import {
    addDeleteButtonToExisting,
    addQuestionGroup, addQuestionGroupInfoToExisting,
    resetQuestionGroup,
    updateGemeenteEnGroteRecruitment
} from "../../Modules/RecruitmentModule";
import {addOptionToList, submitQuestion} from "../../Modules/Questions";
import {GetRecruitmentId} from "../../Modules/IdModules";

let Gemeente = document.getElementById("Gemeente") as HTMLInputElement;
let AantalDeelnemers = document.getElementById("AantalDeelnemers") as HTMLInputElement;
let GemeenteEnSize = document.getElementById("GemeenteEnSize") as HTMLInputElement;

GemeenteEnSize.addEventListener("click", async (e) => {
    e.preventDefault();
    await updateGemeenteEnGroteRecruitment(Gemeente.value,Number(AantalDeelnemers.value));
})

let PercentageQuestionGroup = document.getElementById("PercentageQuestionGroup") as HTMLInputElement;
let NaamQuestionGroup = document.getElementById("NaamQuestionGroup") as HTMLInputElement;
let addQuestionGroupButton = document.getElementById("addQuestionGroup") as HTMLInputElement;
let QuestionGroups = document.getElementById("QuestionGroups") as HTMLElement;

addQuestionGroupButton.addEventListener("click", async (e) => {
    e.preventDefault();
    
    await addQuestionGroup(NaamQuestionGroup.value,Number(PercentageQuestionGroup.value),QuestionGroups)
    await resetQuestionGroup(NaamQuestionGroup,PercentageQuestionGroup)
})

//options
let addOptionBtn = document.getElementById("addOptionBtn") as HTMLButtonElement;
let optionInput = document.getElementById("optionInput") as HTMLInputElement;
let optionsContainer = document.getElementById('optionsContainer') as HTMLDivElement;

//questions 
let addQuestion = document.getElementById("addQuestion") as HTMLButtonElement;
let questionInput = document.getElementById("questionInput") as HTMLInputElement;
let questionList = document.getElementById("questionList") as HTMLInputElement;

addOptionBtn.addEventListener("click", async (e) => {
    e.preventDefault();

    await addOptionToList(optionInput.value,optionsContainer)
    optionInput.value = "";
})

addQuestion.addEventListener("click", async (e) => {
    e.preventDefault();

    await submitQuestion(questionInput.value,`/api/Organizations/AddExtraQuestion/${GetRecruitmentId()}`,
        questionList,optionsContainer,`/api/Organizations/DeleteExtraQuestion`)
    optionInput.value = "";
    questionInput.value = "";
})

addDeleteButtonToExisting(`/api/Organizations/DeleteExtraQuestion`)
addQuestionGroupInfoToExisting()