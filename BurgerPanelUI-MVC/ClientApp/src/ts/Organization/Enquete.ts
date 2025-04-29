import {OptionsInfo, QuestionInfo} from "./QuestionGroup";
let questionGroupId = document.getElementById("questionGroupId") as HTMLInputElement;
let addOptionBtn = document.getElementById("addOptionBtn") as HTMLButtonElement;
let currentOptions: OptionsInfo[] = [];

addOptionBtn.addEventListener("click", async (e) => {
    e.preventDefault();

    let optionInput = document.getElementById("optionInput") as HTMLInputElement;
    currentOptions.push({text: optionInput.value});

    let optionsContainer = document.getElementById('optionsContainer') as HTMLDivElement;

    let optionElement = document.createElement('div');
    optionElement.className = 'd-flex align-items-center mb-2';
    optionElement.id = `${optionInput.value}`;
    optionElement.innerHTML = `
        <span class="flex-grow-1">${optionInput.value}</span>
        <button type="button" class="btn btn-sm btn-outline-danger ms-2 remove-option" id="${optionInput.value}">
            <i class="bi bi-x"></i>
        </button>
    `;

    optionsContainer.appendChild(optionElement);
    optionInput.value = '';

    optionElement.querySelector('.remove-option')?.addEventListener('click', function () {
        optionElement.remove();
        currentOptions = currentOptions.filter(item => item.text !== optionElement.id);
    });
    console.log(currentOptions);
})

let addExtraQuestion = document.getElementById("addExtraQuestion") as HTMLButtonElement;

addExtraQuestion.addEventListener("click", async (e) => {
    e.preventDefault();
    if (currentOptions.length <= 1) {
        //TODO : melding geen opties
    }
    let questionInput = document.getElementById("questionInput") as HTMLInputElement;
    
    let newQuestion: QuestionInfo = {
        questionId: null,
        questionText: questionInput.value,
        optionIds: currentOptions
    };
    const response = await fetch(`/api/Organizations/AddQuestion/${questionGroupId.value}`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(newQuestion)
    });

    if (!response.ok) {
        const errorText = await response.text();
        throw new Error(`Fout bij het toevoegen van QuestionGroup: ${response.status} - ${errorText}`);
    }

    const body: string = await response.json();
    const questionText = questionInput.value;

    const extraQuestionsList = document.getElementById("ExtraQuestionsList") as HTMLDivElement;

    const questionElement = document.createElement('div');
    questionElement.className = 'card mb-3';
    questionElement.id = `${body}`;
    questionElement.innerHTML = `
    <div class="card-body">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <h5 class="card-title mb-0">${questionText}</h5>
            <button class="btn btn-sm btn-outline-danger delete-question" id="${body}">
                <i class="bi bi-trash"></i> Delete
            </button>
        </div>
        <div class="options-container" id="options-${body}">
        </div>
    </div>
`;

    extraQuestionsList.appendChild(questionElement);

    const optionsContainer = document.getElementById(`options-${body}`) as HTMLDivElement;

    currentOptions.forEach((option, index) => {
        const optionElement = document.createElement('div');
        optionElement.className = 'form-check mb-2';
        optionElement.innerHTML = `
        <input class="form-check-input" type="radio" name="question-${body}">
        <label class="form-check-label" for="${body}">
            ${option.text}
        </label>
    `;
        optionsContainer.appendChild(optionElement);
    });

    questionElement.querySelector('.delete-question')?.addEventListener('click', async function () {
        const response = await fetch(`/api/Organizations/DeleteExtraQuestion/${questionElement.id}`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
        });
        if (!response.ok) {
            const errorText = await response.text();
        }
        questionElement.remove();
    });
    let optionsContainer2 = document.getElementById('optionsContainer') as HTMLDivElement;
    //Reset
    currentOptions = [];
    questionInput.value = '';
    optionsContainer2.innerHTML = '';
})
