import {QuestionDto} from "./Interfaces/IRecruitment";

let submit = document.getElementById("submit") as HTMLButtonElement;

submit.addEventListener("click", async (e) => {
    e.preventDefault();

    const radioButtons = document.querySelectorAll('input[type="radio"]:checked') as NodeListOf<HTMLInputElement>;

    let newQuetions: QuestionDto[] = [];
    radioButtons.forEach(radioButton => {
        let newQuestion: QuestionDto = {
            questionId: radioButton.name,
            optionIds: [{
                optionIds: radioButton.id
            }]
        };
        newQuetions.push(newQuestion);
    })


    const response = await fetch(`/api/PanelLids/EnqueteAnswers`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(newQuetions)
    });
})