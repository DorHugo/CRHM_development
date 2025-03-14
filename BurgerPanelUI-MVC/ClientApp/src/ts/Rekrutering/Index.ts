const buttonNewQuestion = document.getElementById("newQuestion");
const extraQuestionsDiv = document.getElementById("ExtraQuestions");
const addExtraQuestions = document.getElementById("addExtraQuestions");
let amountOfQuestions = 0;

buttonNewQuestion?.addEventListener("click", async () => {
    (extraQuestionsDiv as HTMLDivElement).innerHTML += `
        <div class="row" id="question-${amountOfQuestions}">
    <div class="col-sm">
        <label for="Vraag">Vraag</label>
        <input type="text" id="Vraag-${amountOfQuestions}" name="Vraag" class="form-control" required>
    </div>
    <div class="col-sm">
        <label for="Options">Options</label>
        <select id="Options-${amountOfQuestions}" name="Options" class="form-control" required>
            <option value="2">2 Options</option>
            <option value="3">3 Options</option>
            <option value="4">4 Options</option>
            <option value="5">5 Options</option>
        </select>
    </div>
</div>`;
    amountOfQuestions++;
});

addExtraQuestions?.addEventListener("click", async () => {

    let questions = [];

    for (let i = 0; i < amountOfQuestions; i++) {
        let question = document.getElementById(`Vraag-${i}`) as HTMLInputElement;
        let optionCount = document.getElementById(`Options-${i}`) as HTMLSelectElement;

        
        // Add to the questions array
        let options = [];

        for(let i in optionCount.options) {
            options.push("1")
        }

        questions.push({
            QuestionText: question.value,
            Options: options
        });
    }
    
    try {
        let response = await fetch('/api/Rekrutings/newQuestion', {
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