import {GetRequest} from "./RestApi";
import {QuestionStats} from "../Interfaces/IReflection";

export async function loadQuestionStats(enqueteId: string, questionStatContainer: HTMLElement): Promise<void> {
    let QuestionStats: QuestionStats[] = await GetRequest(`/api/Organizations/GetEnqueteQuestionStats/${enqueteId}`)

    QuestionStats.forEach((item) => {
        questionStatContainer.insertAdjacentHTML("beforeend", `
        <h3>${item.questionText}</h3>
        <div class="poll-answers">
                    <div class="poll-answer mb-3" id="${item.questionId}">
                        <small class="text-muted">${item.totalAnswers} stemmen</small>
                    </div>
            </div>
        `)

        item.options.forEach((option) => {
            let options = document.getElementById(`${item.questionId}`) as HTMLDivElement;
            let percentage = (option.amountChosen / item.totalAnswers) * 100

            options.insertAdjacentHTML("beforebegin", `
                <div class="d-flex justify-content-between mb-1">
                    <span>${option.optionText}</span>
                    <span>${option.amountChosen}</span>
                </div>
                <div class="progress" style="height: 20px;">
                    <div class="progress-bar bg-primary"
                                 style="width:${percentage}%"
                                 role="progressbar"
                                 aria-valuenow="${percentage}"
                                 aria-valuemin="0"
                                 aria-valuemax="100">
                    </div>
                </div>
            `)
        })
    })
}