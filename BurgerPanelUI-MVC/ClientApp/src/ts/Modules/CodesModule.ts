import {GetRequest} from "./RestApi";
import {CodesDto} from "../Interfaces/IRecruitment";
import {fillSelectWithOptions} from "./LotingModule";
import {LotingDto} from "../Interfaces/IRecruitment";
import {RecruitmentDto} from "../Interfaces/IRecruitment";
import {Modal} from "bootstrap";

export async function showNextOrPreviousTenCode(chosenQuestionGroup:HTMLSelectElement,currentPosition:number,codesList:HTMLElement): Promise<void> {
    //zoek de codes op samen met current position
    let codes :CodesDto[] = await GetRequest(`/api/Organizations/GetNextOrPreviousTenCodes/${chosenQuestionGroup.value}/${currentPosition}`);
    
    //Zet de html empty en vul daarna met codes waarde
    codesList.innerHTML = "";
    codes.forEach((code) => {
        codesList.insertAdjacentHTML("beforeend", `
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${code.code}</span>
                <span class="badge bg-primary me-2">Used</span>
                <span class="font-monospace">${code.used}</span>
            </div>
        `)
    })
}

export async function loadQuestionGroups(ChosenPanel:HTMLSelectElement,ChosenQuestionGroup:HTMLSelectElement): Promise<void> {
    //geselcteerde optie(QuestionGroup) value krijgen(id)
    let questionGroups:LotingDto[] = await GetRequest(`/api/Organizations/GetQuestionGroups/${ChosenPanel.value}`)
    
    //question groups toevoegen aan de Select
    questionGroups.forEach(questionGroup => {
        fillSelectWithOptions({
            value: questionGroup.lotingId,
            text: questionGroup.name,
        },ChosenQuestionGroup)
    })
}

export async function insertLoadingCircle(loadPlace:HTMLElement){
    loadPlace.innerHTML=`<div class="d-flex justify-content-center">
                      <div class="spinner-border text-primary" role="status">
                            <span class="visually-hidden">Loading...</span>
                        </div>
                    </div>`;
}

export async function showQuestionGroupInfo(questionGroupId:string){
    let questionGroupInfo:RecruitmentDto[] = await GetRequest(`/api/Organizations/GetQuestionGroupInformation/${questionGroupId}`);
    let modalBody = document.getElementById(`modalContent`) as HTMLDivElement;

    modalBody.innerHTML = `
             <div class="card">
                 <div class="card-body">
                    <ul class="list-group list-group-flush">
                      ${questionGroupInfo.map(question => `
                      <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(question.defaultQuestions ?? []).map(q => q.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(question.defaultQuestions ?? []).map(q => (q.optionIds ?? []).map(o => o.text))}</span>
                      </li>
                     `).join('')}
                    </ul>
                </div>
             </div>
        `;
    const modal = new Modal(document.getElementById('questionGroupModal')!);
    modal.show();
    
}
