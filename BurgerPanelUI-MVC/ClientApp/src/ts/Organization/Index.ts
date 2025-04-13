import {Modal} from "bootstrap";

const SubmitRecruitment = document.getElementById("SubmitRecruitment") as HTMLButtonElement;
const recruitmentId = document.getElementById("recruitmentId") as HTMLInputElement;

interface option {
    Id: string;
    Text: string;
}

interface question {
    Id: string;
    Text: string;
    Options: option[];
}

let questionsList: question[] = [];
let questionIdCounter = 0;
let optionIdCounter = 0;

document.addEventListener("DOMContentLoaded", async () => {
    document.getElementById("newQuestionBtn")?.addEventListener("click", addQuestion);
});

//TODO : ZORGEN DAT JE OPTION KUNT VERWIJDEREN EN VRAGEN KUNT VERWIJDEREN

async function addQuestion() {
    const newQuestion: question = {
        Id: questionIdCounter.toString(),
        Text: "",
        Options: []
    }

    questionsList.push(newQuestion);

    const questionsContainer = document.getElementById("questionsContainer") as HTMLElement;

    questionsContainer.insertAdjacentHTML("beforeend", `
     <div class="card p-3 mb-3 shadow-sm">
        <div class="row g-2">
            <div class="col-md-8">
                <input type="text" class="form-control mb-2" id="vraag-${questionIdCounter}" data-Id="${questionIdCounter}" placeholder="Voer een vraag in">
                <div class="input-group">
                    <input type="text" class="form-control" id="optionText-${questionIdCounter}"  placeholder="Nieuwe optie">
                    <button class="btn btn-secondary" id="optionToevoegen-${questionIdCounter}" name="${questionIdCounter}">Toevoegen</button>
                </div>
            </div>
            <div class="col-md-4">
                <div class="border rounded p-2" id="optionContainer-${questionIdCounter}"></div>
            </div>
            <div class="col-md-12">
                <button class="btn btn-danger btn-sm remove-question-btn">Verwijder vraag</button>
            </div>
        </div>
    </div>
    `);

    const questions = document.getElementById(`vraag-${questionIdCounter}`) as HTMLInputElement;
    questions.addEventListener("change", async (e) => {
        e.preventDefault();
        questionsList.forEach((question: question) => {
            const id = questions.dataset.id as string;
            if (question.Id == id) {
                question.Text = questions.value;
            }
        })
    })

    const option = document.getElementById(`optionToevoegen-${questionIdCounter}`) as HTMLButtonElement;
    option.addEventListener("click", async (e) => {
        e.preventDefault();

        const Id = option.name
        const optionText = document.getElementById(`optionText-${Id}`) as HTMLInputElement;

        questionsList.forEach((question: question) => {
            if (question.Id == Id) {
                question.Options?.push({
                    Id: optionIdCounter.toString(),
                    Text: optionText.value
                })
                const injecterenOption = document.getElementById(`optionContainer-${Id}`) as HTMLElement;

                injecterenOption.insertAdjacentHTML("beforeend", `
            <div class="d-flex align-items-center mb-2 border p-2 rounded" data-id="1">
               <span class="flex-grow-1">${optionText.value}</span>
            </div>
            `)
                optionIdCounter++;
            }
        })
    })
    questionIdCounter++;
}



SubmitRecruitment.addEventListener("click", async () => {
    let loadingScreen = document.getElementById("loadingModal") as HTMLElement;
    const loadingModal = new Modal(loadingScreen);
    loadingModal.show(); 
    
    if(questionIdCounter!=0){
    const responseExtraQuestion = await fetch(`/api/Organizations/AddExtraQuestions/${recruitmentId.value}`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(questionsList)
    });

    if (!responseExtraQuestion.ok) {
        console.error("Failed to save extra question:", responseExtraQuestion.statusText);
        throw new Error("Failed to save extra question");
    }
    }
    let gemeente = document.getElementById("Gemeente") as HTMLInputElement;
    let Size = document.getElementById("AantalDeelnemers") as HTMLInputElement;

    const body = {
        Gemeente: gemeente.value,
        SizeOfRecruitment: parseInt(Size.value),
    };

    const response = await fetch(`/api/Organizations/finishRekruitment/${recruitmentId.value}`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(body)
    });
    
    window.location.href = (`../Codes`)
});