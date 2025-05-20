import {OptionsDto} from "../Interfaces/IRecruitment";
import {QuestionDto} from "../Interfaces/IRecruitment";
import {PostRequestWithBodyAndReturnBody,DeleteRequest} from "./RestApi";

let optionsList:OptionsDto[] = []

export async function addOptionToList(text: string,optionsContainer: HTMLDivElement): Promise<boolean> {
    
    //check als deze optie al bestaat
    if(optionsList.filter(item => item.text==text).length > 0)
        return false;
    
    
    //option toevoegen aan de list
    optionsList.push({text: text});

    //option element aanmaken
    let optionElement = document.createElement('div');
    optionElement.className = 'd-flex align-items-center mb-2';
    optionElement.id = `${text}`;
    optionElement.innerHTML = `
        <span class="flex-grow-1">${text}</span>
        <button type="button" class="btn btn-sm btn-outline-danger ms-2 remove-option" id="${text}">
            <i class="bi bi-x"></i>
        </button>
    `;
    
    //het toevoegen aan de container
    optionsContainer.appendChild(optionElement);
    
    //Delete functionaliteit toevoegen
    await deleteOptionToList(optionElement);
    
    return true;
}

export async function deleteOptionToList(optionElement: HTMLDivElement): Promise<void> {
    optionElement.querySelector('.remove-option')?.addEventListener('click', function () {
        optionElement.remove();
        optionsList = optionsList.filter(item => item.text !== optionElement.id);
    });
}

export async function submitQuestion(questionText:string,url:string,element:HTMLElement,optionsContainer: HTMLDivElement,deleteUrl:string):Promise<boolean>{
    //zien dat er meer dan 1 optie is
    if (optionsList.length <= 1)
        return false;

    let newQuestion: QuestionDto = {
        questionId: null,
        questionText: questionText,
        optionIds: optionsList
    };
    
    let questionId:string = await PostRequestWithBodyAndReturnBody(`${url}`,newQuestion)
    const questionElement = document.createElement('div');
    questionElement.id=`${questionId}`;
    questionElement.className = 'mb-3';
    
    await showQuestion(questionText,questionId,questionElement);
    element.appendChild(questionElement);
    await showOptions(questionId);
    await deleteQuestion(questionElement,deleteUrl);
    
    optionsList = [];
    optionsContainer.innerHTML = ""
    
    return true;
}

export async function showQuestion(questionText:string,questionId:string,questionElement:HTMLDivElement):Promise<void>{
    const cardDiv = document.createElement('div');
    cardDiv.className = 'card shadow-sm'; // mb-3 is nu op de outer div
    cardDiv.id = `${questionId}`;
    cardDiv.innerHTML = `
    <div class="card-body p-3">
        <div class="d-flex justify-content-between align-items-start mb-2">
            <h5 class="card-title mb-0 me-3 text-break">${questionText}</h5>
            <button class="btn btn-sm btn-outline-danger delete-question flex-shrink-0" id="${questionId}" type="button" title="Verwijder Vraag">
                <i class="bi bi-trash me-sm-1"></i> <span class="d-none d-sm-inline">Verwijder</span>
            </button>
        </div>
        <div class="options-container mt-2" id="options-${questionId}">
            
        </div>
    </div>`;
    questionElement.appendChild(cardDiv);
}

export async function showOptions(questionId:string):Promise<void>{
    const optionsContainer = document.getElementById(`options-${questionId}`) as HTMLDivElement;

    optionsList.forEach((option) => {
        const optionElement = document.createElement('div');
        optionElement.className = 'form-check mb-2';
        optionElement.innerHTML = `
        <input class="form-check-input" type="radio" name="extra_q_${questionId}" id="${option.text}" value="${option.optionIds}" disabled>
        <label class="form-check-label" for="${option.optionIds}">${option.text}</label> 
    `;
        optionsContainer.appendChild(optionElement);
    });
}

export async function deleteQuestion(questionElement:HTMLElement,deleteUrl:string):Promise<void>{
    questionElement.querySelector('.delete-question')?.addEventListener('click', async function () {
        await DeleteRequest(`${deleteUrl}/${questionElement.id}`)
        questionElement.remove();
    });
}

export async function errorMessage(element:HTMLElement,message:string):Promise<void> {
    
}