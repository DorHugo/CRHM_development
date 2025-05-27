import {GetRecruitmentId} from "./IdModules";
import {GetRequest, PostRequest, PostRequestIfErrorReturn} from "./RestApi";
import {LotingDto, RecruitmentDto, SelectOption} from "../Interfaces/IRecruitment"; // Added QuestionOption based on usage
import {addPiechart, updatePiechart} from "./PieChartModule";

let lotingGroups: LotingDto[] = []

export async function setupLotingPage(): Promise<void> {
    //ophalen van lotingGroups Data
    lotingGroups = await GetRequest(`/api/Organizations/GetQuestionGroups/${GetRecruitmentId()}`);

    if (lotingGroups && lotingGroups.length > 0) {
        //definieren van dataset,labels en title van de eerste loting group voor piechart
        let dataSet: number[] = [lotingGroups[0].aantalDeelnemers,
            lotingGroups[0].aantalAfgewezen,
            lotingGroups[0].aantalNietAangemeld];

        let labels: string[] = ["Deelnemers", // Adjusted label
            "Afgewezen",
            "Niet Aangemeld",]

        //Piechart toevoegen
        await addPiechart(dataSet, labels, "")

        //Eerste questionGroup inladen
        await loadInLotingGroupDetails(lotingGroups[0])

        const pieCharttitle = document.getElementById("selectedGroupNamePie") as HTMLElement;
        pieCharttitle.innerText = lotingGroups[0].name

        const criteriaGekruistTitle = document.getElementById("selectedGroupNameCriteria") as HTMLElement;
        criteriaGekruistTitle.innerText = lotingGroups[0].name
    } else {
        console.warn("No loting groups found for this recruitment.");
        const extraInfoDiv = document.getElementById("ExtraInfoDeelGroep") as HTMLDivElement;
        if (extraInfoDiv) {
            extraInfoDiv.innerHTML = '<p class="text-muted p-3 m-0">Geen lotingsgroepen gevonden.</p>';
            extraInfoDiv.style.display = 'block';
        }
        const pieChartContainer = document.getElementById("PieChartContainer") as HTMLDivElement;
        if (pieChartContainer) {
            pieChartContainer.innerHTML = '<p class="text-muted p-3 m-0">Geen data beschikbaar.</p>';
        }
    }

    // Add event listener for the final loting button
    const finalLotingButton = document.getElementById('FinalLoting');
    finalLotingButton?.addEventListener('click', startFinalLoting);
}

export async function loadInLotingGroupDetails(selectedLotingGroup: LotingDto): Promise<void> {
    try {
        // Extra informatie ophalen
        const QuestionGroupInfo: RecruitmentDto[] = await GetRequest(`/api/Organizations/GetQuestionGroupInformation/${selectedLotingGroup.lotingId}`);

        // Use groupName from API if available, otherwise fallback to selected group name
        const groupName = QuestionGroupInfo.length > 0 && QuestionGroupInfo[0].questionGroupName
            ? QuestionGroupInfo[0].questionGroupName
            : selectedLotingGroup.name;

        const criteriaHtml = QuestionGroupInfo.map(question => {
            const questionTextHtml = (question.defaultQuestions ?? [])
                .map(q => q.questionText)
                .filter(text => text)
                .join('<br>');

            const optionTextHtml = (question.defaultQuestions ?? [])
                .map(q => (q.optionIds ?? [])
                    .map(o => o.text)
                    .join(', ')
                )
                .filter(text => text)
                .join('; ');

            return `
                  <li class="list-group-item d-flex justify-content-between align-items-start bg-transparent border-0 px-0 py-1">
                    <span class="me-3">${questionTextHtml || 'N/A'}</span>
                    <span class="text-nowrap">
                        ${optionTextHtml ? `<span class="badge bg-primary rounded-pill">${optionTextHtml}</span>` : '<span class="badge bg-light text-dark rounded-pill">Geen</span>'}
                    </span>
                </li>
             `;
        }).join('');

        const criteriaDiv = document.getElementById("selectedCriteriaListContainer") as HTMLElement;
        criteriaDiv.innerHTML = `${criteriaHtml}`;

    } catch (error) {
        console.error("Failed to load Loting Group Details:", error);
        let extraInfoDiv = document.getElementById("ExtraInfoDeelGroep") as HTMLDivElement;
        if (extraInfoDiv) {
            extraInfoDiv.innerHTML = `<p class="text-danger p-3 m-0">Kon details niet laden voor ${selectedLotingGroup.name}.</p>`;
            extraInfoDiv.style.display = "block";
        }
    }
}

export async function updateLotingGroup(id: string): Promise<void> {
    //Vind ik welke loting group geselecteert is via id
    let selectedLotingGroup = lotingGroups.find(loting => loting.lotingId === id)

    if (!selectedLotingGroup) {
        console.error(`Loting group with id ${id} not found.`);
        return;
    }

    //definieren van dataset en title met nieuwe gegevens van lotingGroup
    let dataSet: number[] = [selectedLotingGroup.aantalDeelnemers,
        selectedLotingGroup.aantalAfgewezen,
        selectedLotingGroup.aantalNietAangemeld];

    let title: string = selectedLotingGroup.name

    //update van Piechart en groupd details
    await updatePiechart(dataSet, title)
    await loadInLotingGroupDetails(selectedLotingGroup)

    const pieCharttitle = document.getElementById("selectedGroupNamePie") as HTMLElement;
    pieCharttitle.innerText = selectedLotingGroup.name

    const criteriaGekruistTitle = document.getElementById("selectedGroupNameCriteria") as HTMLElement;
    criteriaGekruistTitle.innerText = selectedLotingGroup.name
}

export async function startFinalLoting() {
    const recruitmentId = GetRecruitmentId();
    let response: string[] | null = await PostRequestIfErrorReturn(`/Default/api/Organizations/startFinalLoting/${recruitmentId}`);
    if(response == null)
        window.location.reload();

    console.log(response)
}

export async function startForceFinalLoting() {
    const recruitmentId = GetRecruitmentId();
    await PostRequest(`/Default/api/Organizations/ForceFinalLoting/${recruitmentId}`);
}

export async function fillSelectWithOptions(option: SelectOption, selectElement: HTMLSelectElement): Promise<void> {
    selectElement.insertAdjacentHTML("beforeend", `<option value="${option.value}">${option.text}</option>`)
}

