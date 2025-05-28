import {QuestionDto, RecruitmentDto} from "../Interfaces/IRecruitment";
import {GetRecruitmentId} from "./IdModules";
import {DeleteRequest, PostRequest, PostRequestWithBody, UpdateRequest} from "./RestApi";
import {showQuestionGroupInfo} from "./CodesModule";
import {deleteQuestion} from "./Questions";
import {Modal} from "bootstrap";
import {CheckIfGemeenteExist, GetGroteGemeente} from "./ProvincieInvoiceStadAntwerpen";

export async function updateGemeenteEnGroteRecruitment(gemeente: string, grote: number) {
    let gemeenteEnGrote: RecruitmentDto = {
        recruitmentId: GetRecruitmentId(),
        gemeente: gemeente,
        sizeOfRecruitment: grote,
    };

    await UpdateRequest(`/api/Organizations/UpdateGemeenteEnSizeOfRecruitment`, gemeenteEnGrote, false)
}

export async function addQuestionGroup(name: string, percentage: number, grote: number, divElement: HTMLElement): Promise<string> {
    let newQuestionGroup: RecruitmentDto = {
        recruitmentId: GetRecruitmentId(),
        questionGroupName: name,
        questionGroupPercentage: percentage,
        defaultQuestions: []
    }

    await fillDefaultQuestions(newQuestionGroup);
    let questionGroupID = await PostRequestWithBody(`/api/Organizations/AddQuestionGroup`, newQuestionGroup, true)

    await showNewQuestionGroup(newQuestionGroup, questionGroupID, divElement, grote);

    // Link to show info modal
    let element = document.getElementById(`${questionGroupID}`) as HTMLElement;
    if(element) {
        element.addEventListener('click', async (e) => {
            e.preventDefault();
            await showQuestionGroupInfo(questionGroupID);
        });
    }

    let percentageInput = document.getElementById(`perc-${questionGroupID}`) as HTMLInputElement;
    const PercentageFromTotal = document.getElementById(`totalPercentage-${questionGroupID}`) as HTMLLabelElement;
    if(percentageInput) {
        percentageInput.addEventListener('change', async (e) => {
            await changePercentageQuestionGroup(questionGroupID, percentageInput.value);
            PercentageFromTotal.textContent = `(${berekenPercentageWaarde(grote, Number(percentageInput.value))} Deelnemers)`;
        });
    }
    const groupDiv = document.getElementById(questionGroupID)?.closest('.d-flex');
    const deleteButton = groupDiv?.querySelector('.deleteQuestionGroup') as HTMLButtonElement | null;

    if (deleteButton) {
        deleteButton.id = `delete-${questionGroupID}`;

        deleteButton.addEventListener("click", async (e) => {
            await deleteQuestionGroup(questionGroupID);
            deleteButton.closest(".d-flex")?.remove();
        });
    }

    return questionGroupID;
}

export function berekenPercentageWaarde(cijfer: number, percentage: number): number {
    if (isNaN(cijfer) || isNaN(percentage) || cijfer <= 0) {
        return 0;
    }
    return Math.round((percentage / 100.0) * cijfer);
}


export async function fillDefaultQuestions(newQuestionGroup: RecruitmentDto) {
    const questionCards = document.querySelectorAll<HTMLElement>('.question-card'); 

    questionCards.forEach(card => {
        const questionIdLabel = card.querySelector<HTMLLabelElement>('label[id]');
        if (!questionIdLabel) return;

        const questionId = questionIdLabel.id;
        const checkedRadio = card.querySelector<HTMLInputElement>(`input[name="${questionId}"]:checked`); 

        if (checkedRadio && checkedRadio.value) { 
            let newQuestion: QuestionDto = {
                questionId: questionId,
                optionIds: [{
                    optionIds: checkedRadio.value 
                }]
            };
            newQuestionGroup.defaultQuestions?.push(newQuestion);
        }
    });
}


export async function showNewQuestionGroup(newQuestionGroup: RecruitmentDto, questionGroupId: string, divElement: HTMLElement, totalSize: number) {
    const calculatedParticipants = berekenPercentageWaarde(totalSize, newQuestionGroup.questionGroupPercentage ?? 0);
    
    divElement.insertAdjacentHTML("beforeend", `
    <div class="card criteria-group-card mb-3 clickable-card" id="group-${questionGroupId}">
        <div class="card-body">
            <div class="row align-items-center gy-2 gy-md-0">
                <div class="col-12 col-md-auto text-start">
                    <h5 class="card-title mb-0 group-name">
                        <a id="${questionGroupId}"
                           href="#"
                           class="fw-bold link-primary question-group-link"
                           data-bs-toggle="modal"
                           data-bs-target="#questionGroupModal">
                            ${newQuestionGroup.questionGroupName}
                        </a>
                    </h5>
                </div>
                <div class="col-12 col-md">
                    <div class="d-flex flex-wrap justify-content-start justify-content-md-end align-items-center gy-2">
                        <div class="me-md-3 mt-2 mt-md-0 order-md-1">
                            <div class="d-flex align-items-center">
                                <label for="perc-${questionGroupId}" class="form-label me-2 mb-0 text-nowrap">Percentage:</label>
                                <div class="input-group input-group-sm" style="width: 90px;">
                                    <input type="number" class="form-control form-control-sm percentageGroups" 
                                           id="perc-${questionGroupId}" 
                                           value="${newQuestionGroup.questionGroupPercentage ?? 0}" 
                                           min="0" max="100">
                                    <span class="input-group-text">%</span>
                                </div>
                            </div>
                        </div>
                        <div class="me-md-3 mt-2 mt-md-0 order-md-2">
                            <label class="badge participants-badge" id="totalPercentage-${questionGroupId}">
                                (${calculatedParticipants} Deelnemers)
                            </label>
                        </div>
                        <div class="mt-2 mt-md-0 order-md-3">
                            <button id="delete-${questionGroupId}" 
                                    type="button" 
                                    class="btn btn-sm btn-outline-danger btn-delete-group deleteQuestionGroup"
                                    title="Verwijder Groep">
                                <i class="fas fa-trash-alt d-md-none"></i>
                                <span class="d-none d-md-inline">Verwijder</span>
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
`); 
}


export function addQuestionGroupInfoToExisting() {
    let questionGroups = document.querySelectorAll('.question-group-link');

    questionGroups.forEach(element => {
        element.removeEventListener('click', handleQuestionGroupInfoClick); 
        element.addEventListener('click', handleQuestionGroupInfoClick);
    });
}

async function handleQuestionGroupInfoClick(e: Event) {
    e.preventDefault(); 
    const element = e.currentTarget as HTMLElement;
    await showQuestionGroupInfo(element.id);
}


export function addDeleteButtonToExisting(url: string) {
    let buttons = document.querySelectorAll('.delete-question') as NodeListOf<HTMLElement>;
    buttons.forEach(element => {
        element.addEventListener('click', async (e) => {
            e.preventDefault();
            const element = e.currentTarget as HTMLElement;
            await deleteQuestion(element, url);
        })
    });
}


export async function resetQuestionGroup(NaamQuestionGroup: HTMLInputElement, PercentageQuestionGroup: HTMLInputElement) {
    const questionCards = document.querySelectorAll<HTMLElement>('.question-card');
    questionCards.forEach(card => {
        const noSelectionRadio = card.querySelector<HTMLInputElement>('input[type="radio"][value=""]');
        if (noSelectionRadio) {
            noSelectionRadio.checked = true;
        } else {
            const radios = card.querySelectorAll<HTMLInputElement>('input[type="radio"]');
            radios.forEach(radio => radio.checked = false);
        }
    });

    NaamQuestionGroup.value = "";
    PercentageQuestionGroup.value = "";
}


export async function startRecruitment(gemeente: string, grote: number) {
    const validateList = await validateRecruitmentForm();
    if(validateList.length == 0) {
        const loadingScreen = document.getElementById("loadingModal") as HTMLElement;
        const loadingModal = new Modal(loadingScreen);
        loadingModal.show();

        let recruitmentDto: RecruitmentDto = {
            gemeente: gemeente,
            sizeOfRecruitment: grote,
            recruitmentId: GetRecruitmentId()
        }
        await PostRequestWithBody(`/api/Organizations/finishRekruitment`, recruitmentDto, false);
        loadingModal.hide()
        window.location.reload()
    }else{
        const errorContainer = document.getElementById('recruitmentErrors');
        if (!errorContainer) {
            const newErrorContainer = document.createElement('div');
            newErrorContainer.id = 'recruitmentErrors';
            newErrorContainer.className = 'alert alert-danger mt-3';
            document.querySelector('.text-end.mt-4.pt-3')?.insertAdjacentElement('beforebegin', newErrorContainer);
        }

        const visibleContainer = errorContainer || document.getElementById('recruitmentErrors');
        if (visibleContainer) {
            visibleContainer.classList.remove('d-none');
            visibleContainer.innerHTML = `
                <h5 class="alert-heading">Oeps! Er zijn problemen gevonden:</h5>
                <ul class="mb-0">
                    ${validateList.map(error => `<li>${error}</li>`).join('')}
                </ul>
            `;
        }

        visibleContainer?.scrollIntoView({ behavior: 'smooth', block: 'nearest' });
        return;
    }
  
}
export async function validateRecruitmentForm(): Promise<string[]> {
    const errorList = []
    const hasQuestionGroups = document.querySelectorAll('.criteria-group-card').length > 0;

    const gemeenteInput = document.getElementById('Gemeente') as HTMLInputElement;
    const hasGemeente = gemeenteInput.value.trim();
    let gemeenteCode: string = await CheckIfGemeenteExist(hasGemeente)
    
    const sizeInput = document.getElementById('AantalDeelnemers') as HTMLInputElement;
    const hasValidSize = sizeInput.value.trim() !== '' && parseInt(sizeInput.value) > 0;

    if (!hasQuestionGroups)
        errorList.push("Voeg minstens 1 loting groep toe!")
    

    if (gemeenteCode == null && gemeenteCode == "") 
        errorList.push( "Vul een valide gemeente in!")
    

    if (!hasValidSize)
        errorList.push( "vul een grote van recruitment in!")
    
    if(gemeenteCode != null && gemeenteCode != "") {
        const sizeGemeente = await GetGroteGemeente(gemeenteCode);
        if (sizeGemeente < sizeInput.valueAsNumber)
            errorList.push("Je grote van panel mag niet groter zijn dan je gemeente")
    }
    
    let totalPercentage = 0;
    const percentageInputs = document.querySelectorAll('.percentageGroups') as NodeListOf<HTMLInputElement>;

    percentageInputs.forEach(input => {
        totalPercentage += input.valueAsNumber;
    });

    if (totalPercentage !== 100) 
         errorList.push(`De som van alle percentages moet exact 100% zijn (huidig totaal: ${totalPercentage}%)!`);
    
    return errorList;
}

export async function changePercentageQuestionGroup(questionGroupId: string, percentage: string) {
    const percValue = parseFloat(percentage);
    if (isNaN(percValue) || percValue < 0 || percValue > 100) {
        return;
    }
    await UpdateRequest(`/api/Organizations/changePercentageQuestionGroup/${questionGroupId}/${percValue}`,null,false);

}   

export function addPercentageChangeTOexisting(listForPercentage: NodeListOf<HTMLInputElement>, grote: number) {

    listForPercentage.forEach((element: HTMLInputElement) => {
        element.addEventListener('change', async (e) => {
            e.preventDefault();
            const questionGroupId = element.id.replace('perc-', '');
            const percentageFromTotalLabel = document.getElementById(`totalPercentage-${questionGroupId}`) as HTMLLabelElement | null; // Null check
            console.log("lololol")


            const totalSizeInput = document.getElementById('AantalDeelnemers') as HTMLInputElement;
            const grote = totalSizeInput ? parseInt(totalSizeInput.value, 10) : 0;

            await changePercentageQuestionGroup(questionGroupId, element.value);

            if (percentageFromTotalLabel) {
                percentageFromTotalLabel.textContent = `(${berekenPercentageWaarde(grote, Number(element.value))} Deelnemers)`;
            } else {
                console.warn("Could not find total percentage label for:", questionGroupId);
            }
        })
    });
}


export async function deleteQuestionGroup(questionGroupId: string) {
        await DeleteRequest (`/api/Organizations/deleteQuestionGroup/${questionGroupId}`);
        const questionGroupCard = document.getElementById(`group-${questionGroupId}`);
        if (questionGroupCard) {
            questionGroupCard.remove();
        }
}


export function addDeleteQuestionGroup(listForDelete: NodeListOf<HTMLButtonElement>) {
    listForDelete.forEach((element: HTMLButtonElement) => {
        element.addEventListener('click', async (e) => {
            e.preventDefault();

            const element = e.currentTarget as HTMLButtonElement;
            const questionGroupId = element.id.startsWith('delete-') ? element.id.replace('delete-', '') : element.id;

            await deleteQuestionGroup(questionGroupId);
        });
    });
}
export function addDeleteExtraQuestion(listForDelete: NodeListOf<HTMLButtonElement>) {
    listForDelete.forEach((element: HTMLButtonElement) => {
        element.addEventListener('click', async (e) => {
            e.preventDefault();

            const element = e.currentTarget as HTMLButtonElement;
            const questionGroupId = element.id.startsWith('delete-Question-') ? element.id.replace('delete-Question-', '') : element.id;

            await DeleteRequest(`/api/Organizations/DeleteExtraQuestion/${questionGroupId}`);

            const questionGroupCard = document.getElementById(`extraQuestion-${questionGroupId}`);
            if (questionGroupCard) {
                questionGroupCard.remove();
            }
        });
    });
}
