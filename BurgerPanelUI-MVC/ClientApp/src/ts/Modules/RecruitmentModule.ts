import {QuestionDto, RecruitmentDto} from "../Interfaces/IRecruitment";
import {GetRecruitmentId} from "./IdModules";
import {PostRequest, PostRequestWithBody, PostRequestWithBodyAndReturnBody} from "./RestApi";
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

export async function addQuestionGroup(name:string,percentage:number,grote:number,divElement:HTMLElement):Promise<string> {
    let newQuestionGroup: RecruitmentDto = {
        recruitmentId:GetRecruitmentId(),
        questionGroupName:name,
        questionGroupPercentage:percentage,
        defaultQuestions:[]
    }

    await fillDefaultQuestions(newQuestionGroup);
    let questionGroupID = await PostRequestWithBodyAndReturnBody(`/api/Organizations/AddQuestionGroup`,newQuestionGroup)

    await showNewQuestionGroup(newQuestionGroup,questionGroupID,divElement, grote);
    
    // Link to show info modal
    let element = document.getElementById(`${questionGroupID}`) as HTMLElement; 
    element.addEventListener('click', async (e) => {
        e.preventDefault();
        await showQuestionGroupInfo(questionGroupID);
    });

    let percentageInput = document.getElementById(`perc-${questionGroupID}`) as HTMLInputElement; 
    const PercentageFromTotal = document.getElementById(`totalPercentage-${questionGroupID}`) as HTMLLabelElement;
    percentageInput.addEventListener('change', async (e) => {
        await changePercentageQuestionGroup(questionGroupID,percentageInput.value);
        PercentageFromTotal.textContent = `(${berekenPercentageWaarde(grote,Number(percentageInput.value))} Deelnemers)`;
    });

    const groupDiv = document.getElementById(questionGroupID)?.closest('.d-flex');
    const deleteButton = groupDiv?.querySelector('.deleteQuestionGroup') as HTMLButtonElement | null;

    if (deleteButton) {
        deleteButton.id = `delete-${questionGroupID}`;

        deleteButton.addEventListener("click", async (e) => {
            await deleteQuestionGroup(questionGroupID);
            deleteButton.closest(".d-flex")?.remove();
        });
    } else {
        console.error("Could not find delete button for new group:", questionGroupID);
    }

    return questionGroupID;
}
export function berekenPercentageWaarde(cijfer: number, percentage: number): number {
    if (isNaN(cijfer) || isNaN(percentage) || cijfer <= 0) {
        return 0;
    }
    return Math.round((percentage / 100.0) * cijfer);
}


export async function fillDefaultQuestions(newQuestionGroup:RecruitmentDto) {
    // --- Corrected Logic: Find checked radio for EACH question group ---
    newQuestionGroup.defaultQuestions = []; // Initialize/clear the array
    const questionCards = document.querySelectorAll<HTMLElement>('.question-card'); // Get all question containers

    questionCards.forEach(card => {
        const questionIdLabel = card.querySelector<HTMLLabelElement>('label[id]'); // Find the label with an ID (which is the QuestionId)
        if (!questionIdLabel) return; // Skip if no ID found

        const questionId = questionIdLabel.id;
        const checkedRadio = card.querySelector<HTMLInputElement>(`input[name="${questionId}"]:checked`); // Find the checked radio within this card

        if (checkedRadio && checkedRadio.value) { // Check if a radio is checked AND has a value (ignore 'no selection')
            let newQuestion: QuestionDto = {
                questionId: questionId,
                optionIds: [{
                    optionIds: checkedRadio.value // This is the OptionId
                }]
            };
            newQuestionGroup.defaultQuestions?.push(newQuestion);
        }
        // If no radio (or the 'no selection' radio) is checked for this question, it's simply not added to the criteria for this group.
    });
}


// Updated HTML Generation function
export async function showNewQuestionGroup(newQuestionGroup:RecruitmentDto, questionGroupId:string, divElement:HTMLElement, totalSize: number) {
    const calculatedParticipants = berekenPercentageWaarde(totalSize, newQuestionGroup.questionGroupPercentage ?? 0);

    // Use insertAdjacentHTML on the intended container (e.g., the <section id="QuestionGroups">)
    // Assuming divElement is the section where groups should be added.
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
`); // Changed insert position to 'beforeend' if divElement is the container
}


export function addQuestionGroupInfoToExisting(){
    let questionGroups = document.querySelectorAll('.question-group-link');

    questionGroups.forEach(element => {
        // Prevent adding multiple listeners if this runs more than once
        element.removeEventListener('click', handleQuestionGroupInfoClick); // Remove previous listener if any
        element.addEventListener('click', handleQuestionGroupInfoClick); // Add the new listener
    });
}
// Define the handler function separately to allow removal
async function handleQuestionGroupInfoClick(e: Event) {
    e.preventDefault(); // Prevent default link behavior
    const element = e.currentTarget as HTMLElement; // Get the element the listener is attached to
    await showQuestionGroupInfo(element.id);
}


export function addDeleteButtonToExisting(url:string){
    let buttons = document.querySelectorAll('.delete-question') as NodeListOf<HTMLElement>;
    buttons.forEach(element => {
        element.addEventListener('click', async (e) => {
            e.preventDefault();
            const element = e.currentTarget as HTMLElement;
            await deleteQuestion(element, url);
        })
    });
}


export async function resetQuestionGroup(NaamQuestionGroup:HTMLInputElement,PercentageQuestionGroup:HTMLInputElement){
    // Find the 'no selection' radios and check them, uncheck others
    const questionCards = document.querySelectorAll<HTMLElement>('.question-card');
    questionCards.forEach(card => {
        const noSelectionRadio = card.querySelector<HTMLInputElement>('input[type="radio"][value=""]');
        if (noSelectionRadio) {
            noSelectionRadio.checked = true;
        } else {
            // Fallback: just uncheck all if 'no selection' doesn't exist
            const radios = card.querySelectorAll<HTMLInputElement>('input[type="radio"]');
            radios.forEach(radio => radio.checked = false);
        }
    });

    NaamQuestionGroup.value = "";
    PercentageQuestionGroup.value = "";
}


export async function startRecruitment(gemeente:string,grote:number) {
    const loadingScreen = document.getElementById("loadingModal") as HTMLElement;
    if (!loadingScreen) {
        console.error("Loading modal not found!");
        return; // Prevent errors if modal doesn't exist
    }
    const loadingModal = new Modal(loadingScreen);
    loadingModal.show();

    let recruitmentDto: RecruitmentDto = {
        gemeente: gemeente,
        sizeOfRecruitment: grote,
        recruitmentId: GetRecruitmentId()
    }

    try {
        await PostRequestWithBody(`/api/Organizations/finishRekruitment`, recruitmentDto);
        // Only redirect on success
        window.location.reload()
    } catch (error) {
        console.error("Failed to finish recruitment:", error);
        loadingModal.hide(); // Hide modal on error
        // Optionally: Show an error message to the user
        alert("Er is een fout opgetreden bij het starten van de rekrutering.");
    }
}


export async function changePercentageQuestionGroup(questionGroupId:string,percentage:string) {
    // Basic validation
    const percValue = parseFloat(percentage);
    if (isNaN(percValue) || percValue < 0 || percValue > 100) {
        console.error("Invalid percentage value:", percentage);
        // Optionally: provide user feedback, maybe reset input?
        return;
    }
    await PostRequest(`/api/Organizations/changePercentageQuestionGroup/${questionGroupId}/${percValue}`);

}
export function addPercentageChangeTOexisting(listForPercentage: NodeListOf<HTMLInputElement>,grote:number) {

    listForPercentage.forEach((element: HTMLInputElement) => {
        element.addEventListener('change',async(e )=>{
            e.preventDefault();
            const questionGroupId = element.id.replace('perc-', '');
            const percentageFromTotalLabel = document.getElementById(`totalPercentage-${questionGroupId}`) as HTMLLabelElement | null; // Null check
            console.log("lololol")


            const totalSizeInput = document.getElementById('AantalDeelnemers') as HTMLInputElement;
            const grote = totalSizeInput ? parseInt(totalSizeInput.value, 10) : 0;

            await changePercentageQuestionGroup(questionGroupId,element.value);

            if (percentageFromTotalLabel) {
                percentageFromTotalLabel.textContent = `(${berekenPercentageWaarde(grote,Number(element.value))} Deelnemers)`;
            } else {
                console.warn("Could not find total percentage label for:", questionGroupId);
            }
        })
    });
}


export async function deleteQuestionGroup(questionGroupId:string){
    try {
        await PostRequest(`/api/Organizations/deleteQuestionGroup/${questionGroupId}`);
        const questionGroupCard = document.getElementById(`group-${questionGroupId}`);
        if (questionGroupCard) {
            questionGroupCard.remove();
        } else {
            console.warn("Could not find the group div to remove for:", questionGroupId);
        }
    } catch (error) {
        console.error("Failed to delete question group:", error);
        alert("Verwijderen van de groep is mislukt."); // User feedback
    }

}


export function addDeleteQuestionGroup(listForDelete:NodeListOf<HTMLButtonElement>){
    listForDelete.forEach((element: HTMLButtonElement) => {
        element.addEventListener('click', async (e) => {
            e.preventDefault();

            const element = e.currentTarget as HTMLButtonElement;
            const questionGroupId = element.id.startsWith('delete-') ? element.id.replace('delete-', '') : element.id;

            await deleteQuestionGroup(questionGroupId);
        });
    });
}
