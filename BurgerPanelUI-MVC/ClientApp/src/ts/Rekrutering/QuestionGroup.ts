const Form = document.getElementById("FormId") as HTMLFormElement;
const PercentageQuestionGroup = document.getElementById("PercentageQuestionGroup") as HTMLInputElement;
const NaamQuestionGroup = document.getElementById("NaamQuestionGroup") as HTMLInputElement;
const QuestionGroups = document.getElementById("QuestionGroups") as HTMLHtmlElement;
let QuestionNumber = 0

interface OptionInfo {
    text: string;
    optionIds: string;
}

interface Question {
    questionId: string;
    questionText: string;
    optionIds: OptionInfo[];
}

addEventListener("DOMContentLoaded", async () => {
    const response = await fetch("/api/Rekrutings/DefaultQuestion");
    if (!response.ok) {
        throw new Error(`Fout bij het toevoegen van QuestionGroup ${response.status}`);
    }
    const data: Question[] = await response.json();


    for (const question of data) {
        Form.insertAdjacentHTML("beforebegin", `
            <label id="Question-${QuestionNumber}" data-question-id="${question.questionId}">${question.questionText}</label>
            <div id="${QuestionNumber}"></div>
        `);

        for (const option of question.optionIds) {
            document.getElementById(QuestionNumber.toString())?.insertAdjacentHTML("beforeend", `
                <div class="form-check">
                    <input type="checkbox" class="form-check-input" id="option-${QuestionNumber}" name="SelectedOptions" value="${option.optionIds}"/>
                    <label class="form-check-label" for="${option.optionIds}">${option.text}</label>
                </div>
            `);
        }

        QuestionNumber++;
    }
});


interface QuestionOptionPairDto {
    QuestionId?: string;
    OptionIds?: string[];
}

interface QuestionGroupDto {
    Name: string;
    Percentage: number;
    Questions?: QuestionOptionPairDto[];
}

Form?.addEventListener("submit", async (event) => {
    event.preventDefault();
    const allQuestions: QuestionOptionPairDto[] = [];

    for (let i = 0; i < QuestionNumber; i++) {
        let question = document.getElementById(`Question-${i}`) as HTMLLabelElement;

        const selectedOptions: string[] = [];
        const checkboxes = document.querySelectorAll<HTMLInputElement>(`input[name="SelectedOptions"]:checked[id="option-${i}"]`);
        const selectedOpions = Array.from(checkboxes, checkbox => checkbox.value)
        selectedOptions.push(...selectedOpions);

        const group: QuestionOptionPairDto = {
            QuestionId: question.dataset.questionId?.toString(),
            OptionIds: selectedOptions,
        };
        allQuestions.push(group)
    }
    const bodytje: QuestionGroupDto = {
        Name: NaamQuestionGroup.value,
        Percentage: Number(PercentageQuestionGroup.value),
        Questions: allQuestions
    }

    const response = await fetch("/api/Rekrutings/AddQuestionGroup", {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(bodytje),
    });

    if (!response.ok) {
        throw new Error(`Fout bij het toevoegen van QuestionGroup ${response.status}`);
    }

    const data = await response.json();

    QuestionGroups.insertAdjacentHTML("beforebegin", `
     <div class="d-flex align-items-center border rounded p-2 gap-3 mt-3">
        <label data-QuestionGroup-Id="1" class="fw-bold flex-grow-1">${bodytje.Name}</label>
        <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
        <input type="number" id="GroupsPercentage" value="${bodytje.Percentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    </div>
    `)

    const checkboxes = document.querySelectorAll<HTMLInputElement>('input[type="checkbox"]');
    checkboxes.forEach(checkbox => checkbox.checked = false);
    NaamQuestionGroup.value = "";
    PercentageQuestionGroup.value = "";
});

