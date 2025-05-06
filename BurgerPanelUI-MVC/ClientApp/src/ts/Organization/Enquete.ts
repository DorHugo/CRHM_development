import {OptionsInfo, QuestionInfo} from "./QuestionGroup";

let EnqueteId = document.getElementById("EnqueteId") as HTMLInputElement;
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
    const response = await fetch(`/api/Organizations/AddEnqueteQuestion/${EnqueteId.value}`, {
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
    questionElement.className = 'col-md-6 mb-4';
    questionElement.innerHTML = `
                            <div class="card h-100" id="${body}">
                                <div class="card-body">
                                    <div class="d-flex justify-content-between align-items-center mb-3">
                                        <h5 class="card-title mb-0 text-break">${questionText}</h5>
                                        <button class="btn btn-sm btn-outline-danger delete-question" id="${body}" type="button">
                                            <i class="bi bi-trash"></i> Delete
                                        </button>
                                    </div>
                                    <div class="options-container" id="options-${body}">
                                     
                                    </div>
                                </div>
                            </div>
`;

    extraQuestionsList.appendChild(questionElement);

    const optionsContainer = document.getElementById(`options-${body}`) as HTMLDivElement;

    currentOptions.forEach((option) => {
        const optionElement = document.createElement('div');
        optionElement.className = 'form-check mb-2';
        optionElement.innerHTML = `
            <input class="form-check-input" type="radio" name="question-${body}">
            <label class="form-check-label text-break" for="@option.OptionId">${option.text}</label> 
    `;
        optionsContainer.appendChild(optionElement);
    });

    questionElement.querySelector('.delete-question')?.addEventListener('click', async function () {
        const response = await fetch(`/api/Organizations/DeleteEnqueteQuestion/${questionElement.id}`, {
            method: "DELETE",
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

let loadQuestions = document.getElementById("loadQuestions") as HTMLDivElement;

loadQuestions.addEventListener('click', async (e) => {
    e.preventDefault();

    let questionStatContainer = document.getElementById('questionStatContainer') as HTMLDivElement;

    const response = await fetch(`/api/Organizations/GetEnqueteQuestionStats/${EnqueteId.value}`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json",
        },
    });
    if (!response.ok) {
        const errorText = await response.text();
    }
    let body: QuestionStats[] = await response.json();

    body.forEach((item) => {
        questionStatContainer.insertAdjacentHTML("beforeend", `
        <h3>${item.questionText}</h3>
        <div class="poll-answers">
                    <div class="poll-answer mb-3" id="${item.questionId}">
                        <small class="text-muted">${item.totalAnswers} stemmen</small>
                    </div>
            </div>
        `)

        item.options.forEach((option) => {
            let options = document.getElementById(`${item.questionId}`) as HTMLDivElement;
            let percentage = (option.amountChosen/item.totalAnswers)*100
            
            options.insertAdjacentHTML("beforebegin", `
                <div class="d-flex justify-content-between mb-1">
                    <span>${option.optionText}</span>
                    <span>${option.amountChosen}</span>
                </div>
                <div class="progress" style="height: 20px;">
                    <div class="progress-bar bg-primary"
                                 style="width:${percentage}%"
                                 role="progressbar"
                                 aria-valuenow="${percentage}"
                                 aria-valuemin="0"
                                 aria-valuemax="100">
                    </div>
                </div>
            `)
        })
    })
})

export interface QuestionStats {
    questionId?: string;
    questionText?: string;
    totalAnswers: number;
    options: OptionStats[];
}

export interface OptionStats {
    optionText?: string;
    amountChosen: number;
}