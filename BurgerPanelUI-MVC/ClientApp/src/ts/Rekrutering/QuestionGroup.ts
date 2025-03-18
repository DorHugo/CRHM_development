const Form = document.getElementById("FormId") as HTMLFormElement;
const percentageInput = document.getElementById("PercentageQuestionGroup") as HTMLInputElement;
const nameInput = document.getElementById("NaamQuestionGroup") as HTMLInputElement;
let QuestionNumber = 0;

interface OptionInfo {
    text: string;
    optionIds: string;
}

interface Question {
    questionId: string;
    questionText: string;
    optionIds: OptionInfo[];
}

interface OptionDto {
    optionId: string;
    text: string;
}

interface Question2 {
    questionId: string;
    questionText: string;
    optionIds: string[];
}

interface QuestionGroupDto2 {
    name: string;
    percentage: number;
    questions: Question2[];
    options: OptionDto[];
}

addEventListener("DOMContentLoaded", async () => {
    const response = await fetch("/api/Rekrutings/DefaultQuestion");
    if (!response.ok) {
        throw new Error(`Fout bij het ophalen van QuestionGroup ${response.status}`);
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

Form.addEventListener("submit", async (event) => {
    event.preventDefault();

    const questions: Question2[] = [];
    const options: OptionDto[] = [];
    const optionSet = new Set<string>();

    document.querySelectorAll("[data-question-id]").forEach((questionElement) => {
        const questionId = questionElement.getAttribute("data-question-id")!;
        const questionText = questionElement.textContent || "";

        const selectedOptionIds: string[] = [];
        questionElement.nextElementSibling?.querySelectorAll("input[type=checkbox]:checked").forEach((checkbox) => {
            const inputElement = checkbox as HTMLInputElement;
            const label = inputElement.nextElementSibling as HTMLLabelElement;
            const optionId = inputElement.value;
            selectedOptionIds.push(optionId);

            if (!optionSet.has(optionId)) {
                options.push({ optionId, text: label.textContent || "" });
                optionSet.add(optionId);
            }
        });

        questions.push({ questionId, questionText, optionIds: selectedOptionIds });
    });

    const newQuestionGroup: QuestionGroupDto2 = {
        name: nameInput.value,
        percentage: Number(percentageInput.value),
        questions,
        options
    };

    try {
        const response = await fetch("/api/Rekrutings/AddQuestionGroup", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify(newQuestionGroup),
        });

        if (!response.ok) {
            throw new Error(`Fout bij het toevoegen van QuestionGroup: ${response.status}`);
        }

        alert("QuestionGroup succesvol toegevoegd!");
        Form.reset();
    } catch (error) {
        console.error("Error:", error);
        alert("Er is een fout opgetreden bij het toevoegen van de QuestionGroup.");
    }
});
