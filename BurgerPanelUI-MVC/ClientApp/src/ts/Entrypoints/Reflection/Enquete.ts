import {addOptionToList, submitQuestion} from "../../Modules/Questions";

let EnqueteId = document.getElementById("EnqueteId") as HTMLInputElement;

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

    await addOptionToList(optionInput.value, optionsContainer)
    optionInput.value = "";
})

addQuestion.addEventListener("click", async (e) => {
    e.preventDefault();

    await submitQuestion(questionInput.value, `/api/Organizations/AddEnqueteQuestion/${EnqueteId.value}`,
        questionList, optionsContainer, `/api/Organizations/DeleteEnqueteQuestion`)
    optionInput.value = "";
    questionInput.value = "";
})

