import {QuestionDto, RecruitmentDto} from "../Interfaces/IRecruitment";
import {GetRecruitmentId} from "./IdModules";
import {PostRequestWithBody, PostRequestWithBodyAndReturnBody} from "./RestApi";
import {showQuestionGroupInfo} from "./CodesModule";
import {deleteQuestion} from "./Questions";
import {Modal} from "bootstrap";

export async function updateGemeenteEnGroteRecruitment(gemeente:string,grote:number) {
    let gemeenteEnGrote: RecruitmentDto = {
        recruitmentId:GetRecruitmentId(),
        gemeente: gemeente,
        sizeOfRecruitment: grote,
    };
    
    await PostRequestWithBody(`/api/Organizations/UpdateGemeenteEnSizeOfRecruitment`,gemeenteEnGrote)
}

export async function addQuestionGroup(name:string,percentage:number,divElement:HTMLElement) {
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
           class="fw-bold flex-grow-1 text-decoration-none text-dark question-group-link">${newQuestionGroup.questionGroupName}</a>
        <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
        <input type="number" id="GroupsPercentage" value="${newQuestionGroup.questionGroupPercentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    </div>`)
}

export async function addQuestionGroupInfoToExisting(){
    let questionGroups = document.querySelectorAll('.question-group-link');
    
    questionGroups.forEach(element => {
        element.addEventListener('click', async (e) => {
                await showQuestionGroupInfo(element.id)
        })
    })
}

export async function addDeleteButtonToExisting(url:string){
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

export async function deleteQuestionGroup(){
    //TODO
}