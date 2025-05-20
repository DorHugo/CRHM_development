import {addOptionToList, submitQuestion} from "../../Modules/Questions";
import {loadQuestionStats} from "../../Modules/EnqueteModule";

let EnqueteId = document.getElementById("EnqueteId") as HTMLInputElement;

//options
let addOptionBtn = document.getElementById("addOptionBtn") as HTMLButtonElement;
let optionInput = document.getElementById("optionInput") as HTMLInputElement;
let optionsContainer = document.getElementById('optionsContainer') as HTMLDivElement;

//questions 
let addQuestion = document.getElementById("addQuestion") as HTMLButtonElement;
let questionInput = document.getElementById("questionInput") as HTMLInputElement;
let questionList = document.getElementById("questionList") as HTMLInputElement;

//question inladen
let loadQuestions = document.getElementById("loadQuestions") as HTMLDivElement;
let questionStatContainer = document.getElementById('questionStatContainer') as HTMLDivElement;

addOptionBtn.addEventListener("click", async (e) => {
    e.preventDefault();
    
    await addOptionToList(optionInput.value,optionsContainer)
    optionInput.value = "";
})

addQuestion.addEventListener("click", async (e) => {
    e.preventDefault();
    
    await submitQuestion(questionInput.value,`/api/Organizations/AddEnqueteQuestion/${EnqueteId.value}`,
        questionList,optionsContainer,`/api/Organizations/DeleteEnqueteQuestion`)
    optionInput.value = "";
    questionInput.value = "";
})

loadQuestions.addEventListener('click', async (e) => {
    e.preventDefault();
    
    await loadQuestionStats(EnqueteId.value,questionStatContainer)
})