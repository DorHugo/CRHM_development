const ja = document.getElementById("ja") as HTMLInputElement;

const voorNaam = document.getElementById("voornaam") as HTMLInputElement;
const achterNaam = document.getElementById("achternaam") as HTMLInputElement;

const email = document.getElementById("email") as HTMLInputElement;
const geboorteDatum = document.getElementById("geboortedatum") as HTMLInputElement;

const form = document.getElementById("formId") as HTMLFormElement;
const code = document.getElementById("codeId") as HTMLInputElement;

const rekruitmentId = document.getElementById("recruitmentId") as HTMLInputElement;
const extraQuestionsId = document.getElementById("ExtraQuestions") as HTMLElement;
const extraQuestionAnswer:postExtraQuestions[] = []
let amountExtraQuestions :number = 0;

interface gegevens {
    Meedoen: boolean;
    Voornaam: string;
    Achternaam: string;
    Email: string;
    Geboortedatum: string;
    Code:string;
    ExtraQuestionsAntwoorden:postExtraQuestions[]
}

form.addEventListener("submit", async (e) => {
    e.preventDefault();
    
    if(ja.checked){
        //TODO : POST INTERGEREN VOOR EXTRA QUESTIONS
        for (let i = 0; i < amountExtraQuestions; i++) {
            const radioButtons = document.querySelectorAll(`input[type="radio"][name="SelectedOptions-${i}"]`) as NodeListOf<HTMLInputElement>;
            const QuesiotnId = document.getElementById(`${i}`) as HTMLInputElement;
            const id :string | undefined = QuesiotnId.dataset.id;
            radioButtons.forEach(radio => {
                if (radio.checked) {
                    extraQuestionAnswer.push({
                        OptionId:radio.value,
                        QuestionId:id
                    })
                    console.log(radio.value)
                    console.log(id)
                }
            });       
        }
    }
    const gegevens: gegevens = {
        Meedoen: ja.checked,
        Voornaam: voorNaam.value,
        Achternaam: achterNaam.value,
        Email: email.value,
        Geboortedatum: geboorteDatum.value,
        Code:code.value,
        ExtraQuestionsAntwoorden:extraQuestionAnswer
    }
    const response = await fetch(`/api/Accounts/AanmakenUser`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(gegevens)
    });
})

addEventListener("DOMContentLoaded", async (e) => {
    e.preventDefault();

    const response = await fetch(`/api/Accounts/GetExtraQuestions/${rekruitmentId.value}`, {
        method: "GET",
    })
    
    if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
    }
    if(!(response.status === 204)) {
        const body: questionS[] = await response.json();
        let element = document.getElementById("ExtraQuestionsHeader") as HTMLElement;
        element.innerHTML = 'Extra Questions';
        await addExtraQuestions(body);
    }
   
})
async function addExtraQuestions(body: questionS[]) {
    for (const question of body) {
        extraQuestionsId.insertAdjacentHTML("beforeend", `
    <div class="card mb-3">
        <div class="card-body">
            <label class="form-label fw-bold" data-id="${question.id}" id="${amountExtraQuestions}">${question.text}</label>
            <div id="option-container-${amountExtraQuestions}" class="question-container mt-2"></div>
        </div>
    </div>
`);

        const questionContainer = document.getElementById(`option-container-${amountExtraQuestions}`);
        if (questionContainer) {
            for (const option of question.options) {
                questionContainer.insertAdjacentHTML("beforeend", `
            <div class="form-check mb-2">
                <input type="radio" class="form-check-input" id="option-${amountExtraQuestions}" name="SelectedOptions-${amountExtraQuestions}" value="${option.id}"/>
                <label class="form-check-label" for="option-${amountExtraQuestions}">${option.text}</label>
            </div>
        `);
            }
        }
        amountExtraQuestions++;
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

interface postExtraQuestions {
    QuestionId?: string;
    OptionId?: string;
}


