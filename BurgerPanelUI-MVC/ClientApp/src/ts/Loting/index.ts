const deelgroepen = document.getElementById('deelgroep') as HTMLElement;
const plaatsVragen = document.getElementById('plaatsVragen') as HTMLElement;
const plaatsExtraVragen = document.getElementById('plaatsExtraVragen') as HTMLElement;
const recrtuitmenntid= document.getElementById('recruitmentId') as HTMLInputElement;
interface Groupies {
    name: string,
    lotingId: string
}


//TODO : AL DE QUESTIONGROUPS INLADEN 
//TODO : TERUG KUNNEN LOTEN OP EXTRA VRAGEN CRITERIA

addEventListener("DOMContentLoaded", async (e) => {
    e.preventDefault();
    main();
    LoadQuestions()
    loadExtraQuestion() 
})


async function main() {
    let recruitmentId = document.getElementById("recruitmentId") as HTMLInputElement;
    const Groep = await fetch(`/api/Lotings/GetQuestionGroups/${recruitmentId.value}`);
    if (!Groep.ok) {
        throw new Error(`HTTP error! status: ${Groep.status}`);
    }
    const questions: Groupies[] = await Groep.json();


    for (const question of questions) {
        deelgroepen.insertAdjacentHTML("beforeend", `
            <label>${question.name}</label>
    `)
    }
}

interface OptionInfo {
    text: string;
    optionIds: string;
}

interface Question {
    questionId: string;
    questionText: string;
    optionIds: OptionInfo[];
}

let NumberDefault = 0;
let NumberExtra = 0;

async function LoadQuestions() {
    const response = await fetch("/api/Rekrutings/DefaultQuestion");
    if (!response.ok) {
        throw new Error(`Fout bij het ophalen van QuestionGroup ${response.status}`);
    }
    const data: Question[] = await response.json();

    for (const question of data) {
        plaatsVragen.insertAdjacentHTML("beforebegin", `
                <label id="Question-${NumberDefault}" data-question-id="${question.questionId}">${question.questionText}</label>
                <div id="question-container-${NumberDefault}" class="question-container"></div>
            `);

        const questionContainer = document.getElementById(`question-container-${NumberDefault}`);
        if (questionContainer) {
            for (const option of question.optionIds) {
                questionContainer.insertAdjacentHTML("beforeend", `
                        <div class="form-check">
                            <input type="radio" class="form-check-input" id="option-${NumberDefault}" name="SelectedOptions-${NumberDefault}" value="${option.optionIds}"/>
                            <label class="form-check-label" for="option-${NumberDefault}">${option.text}</label>
                        </div>
                    `);
            }
        }
        NumberDefault++;
    }
}

async function loadExtraQuestion() {
    const response = await fetch(`/api/Accounts/GetExtraQuestions/${recrtuitmenntid.value}`, {
        method: "GET",
    })
    if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
    }

    const body: questionS[] = await response.json();

    for (const question of body) {
        plaatsExtraVragen.insertAdjacentHTML("beforeend", `
    <div class="card mb-3">
        <div class="card-body">
            <label class="form-label fw-bold" data-id="${question.id}" id="${NumberExtra}">${question.text}</label>
            <div id="option-container-${NumberExtra}" class="question-container mt-2"></div>
        </div>
    </div>
`);

        const questionContainer = document.getElementById(`option-container-${NumberExtra}`);
        if (questionContainer) {
            for (const option of question.options) {
                questionContainer.insertAdjacentHTML("beforeend", `
            <div class="form-check mb-2">
                <input type="radio" class="form-check-input" id="option-${NumberExtra}" name="SelectedOptions-${NumberExtra}" value="${option.id}"/>
                <label class="form-check-label" for="option-${NumberExtra}">${option.text}</label>
            </div>
        `);
            }
        }
        NumberExtra++;
    }
}

interface optionS {
    id: string;
    text: string;
}

interface questionS {
    id: string;
    text: string;
    options: optionS[];
}







