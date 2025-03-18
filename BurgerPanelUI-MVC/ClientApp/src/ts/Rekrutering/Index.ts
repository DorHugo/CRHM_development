
const SubmitRecruitment = document.getElementById("SubmitRecruitment") as HTMLButtonElement;

interface option {
    id: number;
    text: string;
}

interface question {
    id: number;
    text: string;
    options: option[];
}

let questions: question[] = [];
let questionIdCounter = 0;
let optionIdCounter = 0;

document.addEventListener("DOMContentLoaded", () => {
    document.getElementById("newQuestionBtn")?.addEventListener("click", addQuestion);
});

function addQuestion() {
    const questionId = questionIdCounter++;
    const questionContainer = document.createElement("div");
    questionContainer.classList.add("card", "p-3", "mb-3", "shadow-sm");
    questionContainer.dataset.id = questionId.toString();

    questionContainer.innerHTML = `
        <div class="row g-2">
            <div class="col-md-8">
                <input type="text" class="form-control question-input mb-2" placeholder="Voer een vraag in">
                <div class="input-group">
                    <input type="text" class="form-control option-input" placeholder="Nieuwe optie">
                    <button class="btn btn-secondary add-option-btn">Toevoegen</button>
                </div>
            </div>
            <div class="col-md-4">
                <div class="options-container border rounded p-2"></div>
         </div>
        </div>
       
    `;

    const optionsContainer = questionContainer.querySelector(".options-container")! as HTMLElement;
    const addOptionBtn = questionContainer.querySelector(".add-option-btn")! as HTMLButtonElement;
    const optionInput = questionContainer.querySelector(".option-input")! as HTMLInputElement;

    addOptionBtn.addEventListener("click", () => {
        if (optionInput.value.trim() !== "") {
            addOption(optionsContainer, optionInput.value, questionId);
            optionInput.value = "";
        }
    });

    document.getElementById("questionsContainer")?.appendChild(questionContainer);
    questions.push({ id: questionId, text: "", options: [] });
}

function addOption(container: HTMLElement, text: string, questionId: number) {
    const optionId = optionIdCounter++;

    const optionElement = document.createElement("div");
    optionElement.classList.add("d-flex", "align-items-center", "mb-2", "border", "p-2", "rounded");
    optionElement.dataset.id = optionId.toString();
    optionElement.innerHTML = `
        <span class="flex-grow-1">${text}</span>
        <button class="btn btn-danger btn-sm ms-2 remove-option-btn">X</button>
    `;

    container.appendChild(optionElement);

    const question = questions.find(q => q.id === questionId);
    question?.options.push({ id: optionId, text });

    optionElement.querySelector(".remove-option-btn")?.addEventListener("click", () => {
        removeOption(optionElement, questionId, optionId);
    });
}

function removeOption(optionElement: HTMLElement, questionId: number, optionId: number) {
    optionElement.remove();
    const question = questions.find(q => q.id === questionId);
    if (question) {
        question.options = question.options.filter(opt => opt.id !== optionId);
    }
}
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
