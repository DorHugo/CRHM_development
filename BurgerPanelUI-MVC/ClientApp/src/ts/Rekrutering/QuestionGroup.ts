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
    OptionText: string;
}

interface Question2 {
    questionId: string;
    questionText: string;
    optionIds: string[];
}

interface QuestionGroupDto2 {
    Name: string;
    percentage: number;
    questions: Question2[];
    options: OptionDto[];
}

document.addEventListener("DOMContentLoaded", async () => {
    try {
        const response = await fetch("/api/Rekrutings/DefaultQuestion");
        if (!response.ok) {
            throw new Error(`Fout bij het ophalen van QuestionGroup ${response.status}`);
        }
        const data: Question[] = await response.json();

        for (const question of data) {
            Form.insertAdjacentHTML("beforebegin", `
                <label id="Question-${QuestionNumber}" data-question-id="${question.questionId}">${question.questionText}</label>
                <div id="question-container-${QuestionNumber}" class="question-container"></div>
            `);

            const questionContainer = document.getElementById(`question-container-${QuestionNumber}`);
            if (questionContainer) {
                for (const option of question.optionIds) {
                    questionContainer.insertAdjacentHTML("beforeend", `
                        <div class="form-check">
                            <input type="checkbox" class="form-check-input" id="option-${QuestionNumber}" name="SelectedOptions" value="${option.optionIds}"/>
                            <label class="form-check-label" for="option-${QuestionNumber}">${option.text}</label>
                        </div>
                    `);
                }
            }

            QuestionNumber++;
        }
    } catch (error) {
        console.error("Error loading questions:", error);
    }
});

Form.addEventListener("submit", async (event) => {
    event.preventDefault();

    const Name = nameInput.value.toString(); 
    if (!Name) {
        alert("❌ Vul een naam in voor de QuestionGroup!");
        return;
    }

    const usedQuestions: Question[] = [];
    const usedOptions: OptionDto[] = [];
    const optionSet = new Set<string>();

    document.querySelectorAll("[data-question-id]").forEach((questionElement) => {
        const usedQuestionId = crypto.randomUUID();
        const questionId = questionElement.getAttribute("data-question-id")!;
        const questionText = questionElement.textContent?.trim() || "";

        if (!questionId) {
            console.warn("⚠️ Skipping element without data-question-id");
            return;
        }

        const selectedOptionInfos: OptionInfo[] = [];
        const questionContainer = questionElement.nextElementSibling;

        if (questionContainer && questionContainer.classList.contains("question-container")) {
            questionContainer.querySelectorAll("input[type=checkbox]:checked").forEach((checkbox) => {
                const inputElement = checkbox as HTMLInputElement;
                const optionId = inputElement.value;
                const optionText = inputElement.nextElementSibling?.textContent || "";

                selectedOptionInfos.push({
                    text: optionText,
                    optionIds: optionId,
                });

                if (!optionSet.has(optionId)) {
                    usedOptions.push({
                        optionId,
                        OptionText: optionText,
                    });
                    optionSet.add(optionId);
                }
            });
        }

        usedQuestions.push({
            questionId: usedQuestionId,
            questionText,
            optionIds: selectedOptionInfos,
        });
    });

    if (usedQuestions.length === 0) {
        alert("❌ Geen vragen geselecteerd!");
        return;
    }

    const newQuestionGroup = {
        Name: Name, 
        percentage: Number(percentageInput.value),
        questions: usedQuestions,
        options: usedOptions
    };

    console.log("📌 Sending payload:", JSON.stringify(newQuestionGroup, null, 2));

    try {
        const response = await fetch("/api/Rekrutings/AddQuestionGroup", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify({ dto: newQuestionGroup }), 
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Fout bij het toevoegen van QuestionGroup: ${response.status} - ${errorText}`);
        }

        alert("✅ QuestionGroup succesvol toegevoegd!");
        Form.reset();
    } catch (error) {
        console.error("❌ Error:", error);
        alert("Er is een fout opgetreden bij het toevoegen van de QuestionGroup.");
    }
});



