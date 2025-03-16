const Form = document.getElementById("FormId") as HTMLFormElement;
const PercentageQuestionGroup = document.getElementById("PercentageQuestionGroup") as HTMLInputElement;
const NaamQuestionGroup = document.getElementById("NaamQuestionGroup") as HTMLInputElement;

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

Form?.addEventListener("submit", async () => {
    const allQuestions:QuestionOptionPairDto[]=[];
    
    for (let i = 0; i < QuestionNumber; i++) {
        let question = document.getElementById(`Question-${i}`) as HTMLInputElement;
        
        const selectedOptions: string[] = [];
        const checkboxes = document.querySelectorAll<HTMLInputElement>('input[name="SelectedOptions"]:checked');
        
        checkboxes.forEach((checkbox) => {
            if(checkbox.id === `option-${i}`) {
                selectedOptions.push(checkbox.value);
            }
        });
        const group: QuestionOptionPairDto={
            QuestionId: question.dataset.questionId?.toString(),
            OptionIds: selectedOptions,
        };
        allQuestions.push(group)
    }
    const bodytje:QuestionGroupDto = {
        Name: NaamQuestionGroup.value,
        Percentage: Number(PercentageQuestionGroup.value),
        Questions: allQuestions
    } 

    try {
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
        alert(`QuestionGroup '${data.name}' successvol toegevoegd!`);
    } catch (error) {
        console.error("Fout bij verzenden");
        alert("Er is een fout bij het toevoegen van QuestionGroup opgetreden")
    }
});