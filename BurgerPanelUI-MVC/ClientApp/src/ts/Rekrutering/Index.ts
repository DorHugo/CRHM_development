import {c} from "vite/dist/node/moduleRunnerTransport.d-CXw_Ws6P";

const buttonNewQuestion = document.getElementById("newQuestion");
const extraQuestionsDiv = document.getElementById("ExtraQuestions");
const addExtraQuestions = document.getElementById("addExtraQuestions");
let amountOfQuestions = 0;



buttonNewQuestion?.addEventListener("click", async () => {
    try {
        const response = await fetch(`/api/Rekrutings/AddExtraQuestion/${amountOfQuestions}`); // Call the API
        if (!response.ok) throw new Error("Failed to load partial view");

        const html = await response.text(); // Get the rendered HTML
        (extraQuestionsDiv as HTMLHtmlElement).insertAdjacentHTML("beforeend", `<div class="row" id="question-${amountOfQuestions}">${html}</div>`);

        amountOfQuestions++;
    } catch (error) {
        console.error("Error adding question:", error);
    }
    
    
});



addExtraQuestions?.addEventListener("click", async () => {

    let questions = [];

    for (let i = 0; i < amountOfQuestions; i++) {
        let question = document.getElementById(`Vraag-${i}`) as HTMLInputElement;
        let optionCount = document.getElementById(`Options-${i}`) as HTMLSelectElement;

        
        // Add to the questions array
        let options = [];

        options.push("1")
        
        questions.push({
            QuestionText: question.value,
            Options: options
        });
    }
    
    try {
        let response = await fetch('/api/Rekrutings/NewQuestion', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(questions)
        });
        if (response.ok) {
        } else {
        }
    } catch (error) {
        console.error("Error submitting questions:", error);
        alert("An error occurred.");
    }
})

