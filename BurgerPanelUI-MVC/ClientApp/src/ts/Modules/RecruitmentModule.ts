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

    // Show the new group visually
    await showNewQuestionGroup(newQuestionGroup,questionGroupID,divElement, grote); // Pass 'grote'

    // --- Attach event listeners to the newly added elements ---

    // Link to show info modal
    let element = document.getElementById(`${questionGroupID}`) as HTMLElement; // Link uses group ID directly
    element.addEventListener('click', async (e) => {
        e.preventDefault(); // Prevent '#' navigation
        await showQuestionGroupInfo(questionGroupID);
    });

    // Percentage input change
    let percentageInput = document.getElementById(`perc-${questionGroupID}`) as HTMLInputElement; // ID uses 'perc-' prefix
    const PercentageFromTotal = document.getElementById(`totalPercentage-${questionGroupID}`) as HTMLLabelElement;
    percentageInput.addEventListener('change', async (e) => {
        await changePercentageQuestionGroup(questionGroupID,percentageInput.value);
        PercentageFromTotal.textContent = `(${berekenPercentageWaarde(grote,Number(percentageInput.value))} Deelnemers)`; // Update text
    });

    // Delete button click
    // Note: The delete button in the new HTML uses the group ID directly as its ID now.
    // If your delete logic relies on 'delete-' prefix, adjust either the HTML ID below or the delete handler.
    // Sticking with the ID used in the Razor example (just the group ID):
    // const deleteButton = document.getElementById(`${questionGroupID}`) as HTMLButtonElement; // This might conflict with the link ID!

    // SAFER: Using the class to find the delete button within the specific group's div
    const groupDiv = document.getElementById(questionGroupID)?.closest('.d-flex'); // Find the parent div using the link's ID
    const deleteButton = groupDiv?.querySelector('.deleteQuestionGroup') as HTMLButtonElement | null;

    if (deleteButton) {
        // Assign the correct ID expected by addDeleteQuestionGroup OR handle deletion directly here
        deleteButton.id = `delete-${questionGroupID}`; // Add the prefix if your handler expects it

        deleteButton.addEventListener("click", async (e) => {
            // Consider calling your existing delete handler or implementing logic here
            // Example: Direct deletion
            await deleteQuestionGroup(questionGroupID);
            deleteButton.closest(".d-flex")?.remove(); // Remove the visual element
            // Or call existing handler if it finds the button correctly:
            // await deleteQuestionGroup(questionGroupID); // Already called inside addDeleteQuestionGroup
        });
    } else {
        console.error("Could not find delete button for new group:", questionGroupID);
    }

    return questionGroupID;
}
export function berekenPercentageWaarde(cijfer: number, percentage: number): number {
    // Ensure calculation handles potential floating point issues and rounds correctly
    if (isNaN(cijfer) || isNaN(percentage) || cijfer <= 0) {
        return 0; // Return 0 or handle appropriately if inputs are invalid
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
    <div class="d-flex align-items-center border rounded p-2 gap-3 mt-2 bg-white">
        <a id="${questionGroupId}"
           href="#"
           class="fw-bold flex-grow-1 link-primary question-group-link"
           data-bs-toggle="modal"
           data-bs-target="#questionGroupModal">
            ${newQuestionGroup.questionGroupName}
        </a>
        <label for="perc-${questionGroupId}" class="mb-0 small text-nowrap">Percentage:</label>
        <input type="number" id="perc-${questionGroupId}" value="${newQuestionGroup.questionGroupPercentage ?? 0}" class="form-control form-control-sm text-center percentageGroups" style="width: 75px;" min="0" max="100" step="any">
        <label for="" id="totalPercentage-${questionGroupId}" class="mb-0 small text-muted text-nowrap">
            (${calculatedParticipants} Deelnemers)
        </label>
        <button id="delete-${questionGroupId}" type="button" class="btn btn-sm btn-outline-danger deleteQuestionGroup" title="Verwijder Groep">
             <i class="bi bi-trash"></i>
        </button>
    </div>`); // Changed insert position to 'beforeend' if divElement is the container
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
    console.log("Existing delete buttons found:", buttons.length);
    buttons.forEach(element => {
        // Prevent adding multiple listeners if this runs more than once
        element.removeEventListener('click', handleDeleteQuestionClick);
        element.addEventListener('click', handleDeleteQuestionClick);
    });
}
// Define the handler function separately
async function handleDeleteQuestionClick(e: Event) {
    e.preventDefault();
    const element = e.currentTarget as HTMLElement;
    // Assuming the URL is constant or can be derived
    // If url needs to be passed dynamically, this approach needs adjustment
    const deleteUrl = `/api/Organizations/deleteQuestion`; // Hardcoding example, adjust as needed
    await deleteQuestion(element, deleteUrl); // Pass element and URL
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
        window.location.href = (`../Codes`);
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
        // Prevent adding multiple listeners
        element.removeEventListener('change', handlePercentageChange);
        element.addEventListener('change', handlePercentageChange);
    });
}
// Define the handler function separately
async function handlePercentageChange(e: Event) {
    const element = e.currentTarget as HTMLInputElement;
    const questionGroupId = element.id.replace('perc-', ''); // Adjust ID extraction if needed
    const percentageFromTotalLabel = document.getElementById(`totalPercentage-${questionGroupId}`) as HTMLLabelElement | null; // Null check

    // Assuming 'grote' (total size) is accessible here.
    // If not, you'll need to retrieve it from the DOM (e.g., #AantalDeelnemers input) or store it somewhere accessible.
    const totalSizeInput = document.getElementById('AantalDeelnemers') as HTMLInputElement;
    const grote = totalSizeInput ? parseInt(totalSizeInput.value, 10) : 0; // Get current total size

    await changePercentageQuestionGroup(questionGroupId,element.value);

    if (percentageFromTotalLabel) {
        percentageFromTotalLabel.textContent = `(${berekenPercentageWaarde(grote,Number(element.value))} Deelnemers)`;
    } else {
        console.warn("Could not find total percentage label for:", questionGroupId);
    }
}


export async function deleteQuestionGroup(questionGroupId:string){
    // Add confirmation dialog
    if (!confirm(`Weet u zeker dat u de groep met ID ${questionGroupId} wilt verwijderen?`)) {
        return; // Stop if user cancels
    }
    try {
        await PostRequest(`/api/Organizations/deleteQuestionGroup/${questionGroupId}`);
        // Remove the element from the DOM only after successful API call
        const questionGroupDiv = document.getElementById(questionGroupId)?.closest(".d-flex") ?? document.getElementById(`delete-${questionGroupId}`)?.closest(".d-flex");
        if (questionGroupDiv) {
            questionGroupDiv.remove();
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
        // Prevent adding multiple listeners
        element.removeEventListener('click', handleDeleteGroupClick);
        element.addEventListener('click', handleDeleteGroupClick);
    });
}
// Define the handler function separately
async function handleDeleteGroupClick(e: Event) {
    const element = e.currentTarget as HTMLButtonElement;
    // Extract ID based on the button's ID format (e.g., 'delete-GROUPID' or just 'GROUPID')
    const questionGroupId = element.id.startsWith('delete-') ? element.id.replace('delete-', '') : element.id;

    await deleteQuestionGroup(questionGroupId);

    // Note: DOM removal is now handled inside deleteQuestionGroup on success
    // const questionGroupDiv = element.closest(".d-flex");
    // if (questionGroupDiv) {
    //     questionGroupDiv.remove();
    // }
}