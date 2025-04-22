import {Modal} from "bootstrap";

let Gemeente = document.getElementById("Gemeente") as HTMLInputElement;
let AantalDeelnemers = document.getElementById("AantalDeelnemers") as HTMLInputElement;
let RecruitmentId = document.getElementById("recruitmentId") as HTMLInputElement;

let GemeenteEnSize = document.getElementById("GemeenteEnSize") as HTMLInputElement;
GemeenteEnSize.addEventListener("click", async (e) => {
    e.preventDefault();
    let recruitmentViewModel: RecruitmentViewModel = {
        recruitmentId: RecruitmentId.value,
        gemeente: Gemeente.value,
        sizeOfRecruitment: Number(AantalDeelnemers.value)
    }
    const response = await fetch(`/api/Organizations/UpdateGemeenteEnSizeOfRecruitment`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(recruitmentViewModel)
    });
})

let Form = document.getElementById("FormId") as HTMLFormElement;
let PercentageQuestionGroup = document.getElementById("PercentageQuestionGroup") as HTMLInputElement;

PercentageQuestionGroup.addEventListener("change", async (e) => {
    const errorSpan = document.getElementById('percentageError') as HTMLElement;
    const value = parseFloat(PercentageQuestionGroup.value) || 0;

    if (value > 100 || value < 0) {
        errorSpan.classList.remove('d-none');
        PercentageQuestionGroup.classList.add('is-invalid');
    } else {
        errorSpan.classList.add('d-none');
        PercentageQuestionGroup.classList.remove('is-invalid');
    }
})

Form.addEventListener("submit", async (event) => {
    event.preventDefault();
    let newQuestionGroup: RecruitmentViewModel = {
        defaultQuestions: []
    };

    let NaamQuestionGroup = document.getElementById("NaamQuestionGroup") as HTMLInputElement;

    newQuestionGroup.questionGroupName = NaamQuestionGroup.value;
    newQuestionGroup.questionGroupPercentage = Number(PercentageQuestionGroup.value);
    newQuestionGroup.recruitmentId = RecruitmentId.value;

    const radioButtons = document.querySelectorAll('input[type="radio"]:checked') as NodeListOf<HTMLInputElement>;

    radioButtons.forEach(radioButton => {
        let newQuestion: QuestionInfo = {
            questionId: radioButton.id,
            optionIds: [{
                optionIds: radioButton.value
            }]
        };
        newQuestionGroup.defaultQuestions?.push(newQuestion);
    })

    const response = await fetch(`/api/Organizations/AddQuestionGroup`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(newQuestionGroup)
    });

    if (!response.ok) {
        const errorText = await response.text();
        throw new Error(`Fout bij het toevoegen van QuestionGroup: ${response.status} - ${errorText}`);
    }
    let body:string = await response.json();
    let QuestionGroups = document.getElementById("QuestionGroups") as HTMLInputElement;
    QuestionGroups.insertAdjacentHTML("beforebegin", `
     <div class="d-flex align-items-center border rounded p-2 gap-3 mt-3">
        <a id="${body}" 
           class="fw-bold flex-grow-1 text-decoration-none text-dark question-group-link">${newQuestionGroup.questionGroupName}</a>
        <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
        <input type="number" id="GroupsPercentage" value="${newQuestionGroup.questionGroupPercentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    </div>
    `)
    
    let element = document.getElementById(`${body}`) as HTMLElement;
    element.addEventListener('click', async (e) => {
        const response = await fetch(`/api/Organizations/GetQuestionGroupInformation/${element.id}`, {
            method: "GET",
        });
        const body: RecruitmentViewModel[] = await response.json();

        let modalBody = document.getElementById(`modalContent`) as HTMLDivElement;

        modalBody.innerHTML = `
             <div class="card">
                 <div class="card-body">
                    <ul class="list-group list-group-flush">
                      ${body.map(question => `
                      <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(question.defaultQuestions ?? []).map(q => q.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(question.defaultQuestions ?? []).map(q => (q.optionIds ?? []).map(o => o.text))}</span>
                      </li>
                     `).join('')}
                    </ul>
                </div>
             </div>
        `;
        const modal = new Modal(document.getElementById('questionGroupModal')!);
        modal.show();
    })  

    const radios = document.querySelectorAll<HTMLInputElement>('input[type="radio"]');
    radios.forEach(radio => radio.checked = false);
    NaamQuestionGroup.value = "";
    PercentageQuestionGroup.value = "";

    Form.reset();
})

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

    let newExtraQuestion: RecruitmentViewModel = {
        recruitmentId: RecruitmentId.value,
        extraQuestions: []
    }
    let newQuestion: QuestionInfo = {
        questionId: null,
        questionText: questionInput.value,
        optionIds: currentOptions
    };
    newExtraQuestion.extraQuestions?.push(newQuestion);
    const response = await fetch(`/api/Organizations/addExtraQuestion`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(newExtraQuestion)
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

export interface RecruitmentViewModel {
    recruitmentId?: string | null;
    gemeente?: string | null;
    sizeOfRecruitment?: number | null;
    questionGroupName?: string | null;
    questionGroupPercentage?: number | null;
    defaultQuestions?: QuestionInfo[] | null;
    extraQuestions?: QuestionInfo[] | null;
}

export interface QuestionInfo {
    questionId: string | null;
    questionText?: string | null;
    optionIds?: OptionsInfo[] | null;
}

export interface OptionsInfo {
    text?: string | null;
    optionIds?: string | null; // Guid wordt string in TypeScript
}

addEventListener("DOMContentLoaded", async (e) => {
    e.preventDefault();
    let buttons = document.querySelectorAll('.delete-question');

    buttons.forEach(element => {
        element.addEventListener('click', async (e) => {
            e.preventDefault();

            const response = await fetch(`/api/Organizations/DeleteExtraQuestion/${element.id}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                },
            });
            if (!response.ok) {
                const errorText = await response.text();
            }
            let div = document.getElementById(`${element.id}`) as HTMLDivElement;
            div.remove();
        });
    })
    
    let questionGroups = document.querySelectorAll('.question-group-link');
    
    
    questionGroups.forEach(element => {
        element.addEventListener('click', async (e) => {
            const response = await fetch(`/api/Organizations/GetQuestionGroupInformation/${element.id}`, {
              method: "GET",
            });
            const body: RecruitmentViewModel[] = await response.json();
            
            let modalBody = document.getElementById(`modalContent`) as HTMLDivElement;

            modalBody.innerHTML = `
    <div class="card">
        <div class="card-body">
            <ul class="list-group list-group-flush">
                ${body.map(question => `
                    <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(question.defaultQuestions ?? []).map(q => q.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(question.defaultQuestions ?? []).map(q => (q.optionIds ?? []).map(o => o.text))}</span>
                    </li>
                `).join('')}
            </ul>
        </div>
    </div>
`;
            const modal = new Modal(document.getElementById('questionGroupModal')!);
            modal.show();
        })
    })


})

