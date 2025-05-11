import {QuestionDto, RecruitmentDto} from "../Interfaces/IRecruitment";
import {GetRecruitmentId} from "./IdModules";
import {PostRequest, PostRequestWithBody, PostRequestWithBodyAndReturnBody} from "./RestApi";
import {showQuestionGroupInfo} from "./CodesModule";
import {deleteQuestion} from "./Questions";
import {Modal} from "bootstrap";

export async function updateGemeenteEnGroteRecruitment(gemeente:string,grote:number,tenantId:string) {
    let gemeenteEnGrote: RecruitmentDto = {
        recruitmentId:GetRecruitmentId(),
        gemeente: gemeente,
        sizeOfRecruitment: grote,
    };
    
    await PostRequestWithBody(`/${tenantId}/api/Organizations/UpdateGemeenteEnSizeOfRecruitment`,gemeenteEnGrote)
}

export async function addQuestionGroup(name:string,percentage:number,grote:number,divElement:HTMLElement):Promise<string> {
    let newQuestionGroup: RecruitmentDto = {
        recruitmentId:GetRecruitmentId(),
        questionGroupName:name,
        questionGroupPercentage:percentage,
        defaultQuestions:[]
    }
    
    await fillDefaultQuestions(newQuestionGroup);
    let questionGroupID = await PostRequestWithBodyAndReturnBody(`/api/Organizations/AddQuestionGroup`,newQuestionGroup)
    
    await showNewQuestionGroup(newQuestionGroup,questionGroupID,divElement)
    
    let element = document.getElementById(`${questionGroupID}`) as HTMLElement;
    element.addEventListener('click', async (e) => {
        await showQuestionGroupInfo(questionGroupID)
    })
    
    let percentageInput = document.getElementById(`GroupsPercentage-${questionGroupID}`) as HTMLInputElement;
    const PercentageFromTotal = document.getElementById(`totalPercentage-${questionGroupID}`) as HTMLLabelElement
    percentageInput.addEventListener('change', async (e) => {
        await changePercentageQuestionGroup(questionGroupID,percentageInput.value)
        PercentageFromTotal.textContent = `(${berekenPercentageWaarde(grote,Number(percentageInput.value))})`
    })
    
    const deleteButton = document.getElementById(`delete-${questionGroupID}`) as HTMLButtonElement;
    deleteButton.addEventListener("click", async (e) => {
        await deleteQuestionGroup(questionGroupID)
    })
    return questionGroupID
    
}
export function berekenPercentageWaarde(cijfer: number, percentage: number): number {
    return Math.round((percentage / 100) * cijfer);
}

export async function fillDefaultQuestions(newQuestionGroup:RecruitmentDto) {
    let radioButtons = document.querySelectorAll('input[type="radio"]:checked') as NodeListOf<HTMLInputElement>;

    radioButtons.forEach(radioButton => {
        let newQuestion: QuestionDto = {
            questionId: radioButton.id,
            optionIds: [{
                optionIds: radioButton.value
            }]
        };
        newQuestionGroup.defaultQuestions?.push(newQuestion);
    })
}

export async function showNewQuestionGroup(newQuestionGroup:RecruitmentDto,questionGroupId:string,divElement:HTMLElement) {
    divElement.insertAdjacentHTML("beforebegin", `
    <div class="d-flex align-items-center border rounded p-2 gap-3 mt-3">
   <a id="${questionGroupId}" 
       class="fw-bold flex-grow-1 link-primary question-group-link">
        ${newQuestionGroup.questionGroupName}
    </a>
    <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
    <input type="number" id="GroupsPercentage-${questionGroupId}" value="${newQuestionGroup.questionGroupPercentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    <label for="GroupsPercentage" id="totalPercentage-${questionGroupId}" class="mb-0 small"></label>
    <button id="delete-${questionGroupId}" class="btn btn-sm btn-danger">Delete</button>
</div>`)
}

export function addQuestionGroupInfoToExisting(){
    let questionGroups = document.querySelectorAll('.question-group-link');
    
    questionGroups.forEach(element => {
        element.addEventListener('click', async (e) => {
                await showQuestionGroupInfo(element.id)
        })
    })
}

export function addDeleteButtonToExisting(url:string){
    let buttons = document.querySelectorAll('.delete-question') as NodeListOf<HTMLElement>;
    console.log(buttons)
    buttons.forEach(element => {
        element.addEventListener('click', async (e) => {
            e.preventDefault();
            await deleteQuestion(element, `${url}`)
        })
    })
}


export async function resetQuestionGroup(NaamQuestionGroup:HTMLInputElement,PercentageQuestionGroup:HTMLInputElement){
    const radios = document.querySelectorAll<HTMLInputElement>('input[type="radio"]');
    radios.forEach(radio => radio.checked = false);
    NaamQuestionGroup.value = "";
    PercentageQuestionGroup.value = "";
}

export async function startRecruitment(gemeente:string,grote:number) {
    const loadingScreen = document.getElementById("loadingModal") as HTMLElement;
    const loadingModal = new Modal(loadingScreen);
    loadingModal.show()

    let recruitmentDto: RecruitmentDto = {
        gemeente: gemeente,
        sizeOfRecruitment: grote,
        recruitmentId: GetRecruitmentId()
    }

    await PostRequestWithBody(`/api/Organizations/finishRekruitment`, recruitmentDto)

    window.location.href = (`../Codes`)
}

export async function changePercentageQuestionGroup(questionGroupId:string,percentage:string) {
    await PostRequest(`/api/Organizations/changePercentageQuestionGroup/${questionGroupId}/${percentage}`)
    
}
export function addPercentageChangeTOexisting(listForPercentage: NodeListOf<HTMLInputElement>,grote:number) {

    listForPercentage.forEach((element: HTMLInputElement) => {
        element.addEventListener("change", async (e) => {
            const PercentageFromTotal = document.getElementById(`totalPercentage-${element.id}`) as HTMLLabelElement
            await changePercentageQuestionGroup(element.id,element.value)
            PercentageFromTotal.textContent = `(${berekenPercentageWaarde(grote,Number(element.value))})`
        })
    })
}

export async function deleteQuestionGroup(questionGroupId:string){
    await PostRequest(`/api/Organizations/deleteQuestionGroup/${questionGroupId}`)
    
}

export function addDeleteQuestionGroup(listForDelete:NodeListOf<HTMLButtonElement>){
    listForDelete.forEach((element: HTMLButtonElement) => {
        element.addEventListener("click", async (e) => {
            const questionGroupId = element.id.replace('delete-', '')

            await deleteQuestionGroup(questionGroupId);

            const questionGroupDiv = element.closest(".d-flex");

            if (questionGroupDiv) {
                questionGroupDiv.remove();
            }
        })
    })
}