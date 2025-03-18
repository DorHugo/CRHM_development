const buttonNewQuestion = document.getElementById("newQuestion");
const extraQuestionsDiv = document.getElementById("ExtraQuestions");
const addExtraQuestions = document.getElementById("addExtraQuestions");
const SubmitRecruitment = document.getElementById("SubmitRecruitment") as HTMLButtonElement;
let amountOfQuestions = 0;


buttonNewQuestion?.addEventListener("click", async () => {
        (extraQuestionsDiv as HTMLHtmlElement).insertAdjacentHTML("beforeend", `
<div class="row" id="question-${amountOfQuestions}">$<div class="col-sm">
        <label for="Vraag-${amountOfQuestions}">Vraag</label>
        <input type="text" id="Vraag-${amountOfQuestions}" name="Vraag-${amountOfQuestions}" class="form-control" required>
    </div>
    <div class="col-sm">
        <label for="Options-${amountOfQuestions}">Options</label>
        <select id="Options-${amountOfQuestions}" name="Options" class="form-control" required>
        </select>
    </div>
    <div class="col-sm">
        <button type="button" class="btn btn-success ms-2" id="">add Option</button>
    </div>
    </div>`);

        amountOfQuestions++;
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
interface Recruitment {
    Gemeente: string;
    SizeOfRecruitment: number;
}

SubmitRecruitment.addEventListener("click", async () => {
    let gemeente = document.getElementById("Gemeente") as HTMLInputElement
    let Size = document.getElementById("AantalDeelnemers") as HTMLInputElement
    
    const body:Recruitment = {
        Gemeente:gemeente.value,
        SizeOfRecruitment:parseInt(Size.value),
    }
    
    let response = await fetch('/api/Rekrutings/finishRekruitment', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(body)
    });
    if (!response.ok) {
        console.log("oepsie we have little problem")
    }
})
