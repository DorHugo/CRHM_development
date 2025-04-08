const Form = document.getElementById("FormId") as HTMLFormElement;
const percentageInput = document.getElementById("PercentageQuestionGroup") as HTMLInputElement;
const nameInput = document.getElementById("NaamQuestionGroup") as HTMLInputElement;
const QuestionGroups = document.getElementById("QuestionGroups") as HTMLHtmlElement;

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

interface QuestionGroupDto {
    Name: string | null;
    percentage: number;
    questions: Question[];
    options: OptionDto[];
}

//TODO : CHECKEN OP PERCENTAGE ZODAT HET ALTIJD OP 100 UITKOMT EN NIET MEER DAN 100 KAN ZIJN


document.addEventListener("DOMContentLoaded", async () => {
    try {
        const response = await fetch("/api/Organizations/DefaultQuestion");
        if (!response.ok) {
            throw new Error(`Fout bij het ophalen van QuestionGroup ${response.status}`);
        }
        const data: Question[] = await response.json();

        console.log("Geresponseerde data van backend:", data);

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
                            <input type="radio" class="form-check-input" id="option-${QuestionNumber}" name="SelectedOptions-${QuestionNumber}" value="${option.optionIds}"/>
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

    const Name = nameInput.value
    if (!Name) {
        alert("Vul een naam in voor de QuestionGroup!");
        return;
    }

    console.log("Name Input Value:", nameInput.value);

    const usedQuestions: Question[] = [];
    const usedOptions: OptionDto[] = [];
    const optionSet = new Set<string>();

    document.querySelectorAll("[data-question-id]").forEach((questionElement) => {
        function generateUUID(): string {
            const array = new Uint8Array(16);
            crypto.getRandomValues(array);
            
            return [...array].map((b, i) =>
                [4, 6, 8, 10].includes(i) ? (b & 0x3f | 0x80).toString(16).padStart(2, "0") :
                    b.toString(16).padStart(2, "0")
            ).join("").replace(/^(.{8})(.{4})(.{4})(.{4})(.{12})$/, "$1-$2-$3-$4-$5");
        }
        const usedQuestionId = generateUUID();
        const questionText = questionElement.textContent?.trim() || "";

        const selectedOptionInfos: OptionInfo[] = [];
        const questionContainer = questionElement.nextElementSibling;

        if (questionContainer && questionContainer.classList.contains("question-container")) {
            questionContainer.querySelectorAll("input[type=radio]:checked").forEach((radio) => {
                const inputElement = radio as HTMLInputElement;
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

    const newQuestionGroupdto: QuestionGroupDto = {
        Name: Name,
        percentage: Number(percentageInput.value),
        questions: usedQuestions,
        options: usedOptions
    }

    const response = await fetch(`/api/Organizations/AddQuestionGroup/${recruitmentId.value}`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(newQuestionGroupdto)
    });

    if (!response.ok) {
        const errorText = await response.text();
        throw new Error(`Fout bij het toevoegen van QuestionGroup: ${response.status} - ${errorText}`);
    }

    const data = await response.json();

    QuestionGroups.insertAdjacentHTML("beforebegin", `
     <div class="d-flex align-items-center border rounded p-2 gap-3 mt-3">
        <label data-QuestionGroup-Id="1" class="fw-bold flex-grow-1">${newQuestionGroupdto.Name}</label>
        <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
        <input type="number" id="GroupsPercentage" value="${newQuestionGroupdto.percentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    </div>
    `)

    const radios = document.querySelectorAll<HTMLInputElement>('input[type="radio"]');
    radios.forEach(radio => radio.checked = false);
    nameInput.value = "";
    percentageInput.value = "";

    Form.reset();
});




