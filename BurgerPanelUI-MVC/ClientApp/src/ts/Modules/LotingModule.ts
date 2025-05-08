import {GetRecruitmentId} from "./IdModules";
import {GetRequest, PostRequestIfErrorReturn} from "./RestApi";
import {LotingDto} from "../Interfaces/IRecruitment";
import {addPiechart, updatePiechart} from "./PieChartModule";
import {RecruitmentDto} from "../Interfaces/IRecruitment";
import {SelectOption} from "../Interfaces/IRecruitment";

let lotingGroups:LotingDto[] = []

export async function setupLotingPage():Promise<void> {
    //ophalen van lotingGroups Data
    lotingGroups = await GetRequest(`/api/Organizations/GetQuestionGroups/${GetRecruitmentId()}`);
    
    //definieren van dataset,labels en title van de eerste loting group voor piechart
    let dataSet:number[] = [lotingGroups[0].aantalDeelnemers,
                            lotingGroups[0].aantalAfgewezen,
                            lotingGroups[0].aantalNietAangemeld];
    
    let labels:string[] = [ "aantal Deelnemerts",
                            "aantal Afgewezen",
                            "aantal Niet Aangemeld",]    
    let title:string = lotingGroups[0].name
    
    //Piechart toevoegen
    await addPiechart(dataSet,labels,title)
    
    //Eerste questionGroup inladen
    await loadInLotingGroupDetails(lotingGroups[0])
    
    //Select vullen met de loting Groups
    let LotingGroups = document.getElementById("LotingGroups") as HTMLSelectElement;
    lotingGroups.forEach(lotingGroup => {
        fillSelectWithOptions({
            text: lotingGroup.name,
            value: lotingGroup.lotingId,
        },LotingGroups)
    })
    
}

export async function loadInLotingGroupDetails(selectedLotingGroup:LotingDto):Promise<void> {
    // Extra informatie ophalen
    let QuestionGroupInfo:RecruitmentDto[] = await GetRequest(`/api/Organizations/GetQuestionGroupInformation/${selectedLotingGroup.lotingId}`)

    //Gooi ik alles in een bestaande div en pas deze aan met gegevens die ik net heb opgegaald
    let extraInfoDiv = document.getElementById("ExtraInfoDeelGroep") as HTMLDivElement;
    extraInfoDiv.style.display = "block";
    extraInfoDiv.innerHTML = `
       <h3 class="mt-0 mb-3">${QuestionGroupInfo[0].questionGroupName}</h3>
    <div class="row">
        <div class="col-md-6 pr-md-2">
            <h5>Gekruiste Criteria</h5>
            <ul class="list-group list-group-flush">
                      ${QuestionGroupInfo.map(question => `
                      <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(question.defaultQuestions ?? []).map(q => q.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(question.defaultQuestions ?? []).map(q => (q.optionIds ?? []).map(o => o.text))}</span>
                      </li>
                     `).join('')}
                    </ul>
        </div>
        <div class="col-md-6 pl-md-2">
            <h5>Aangemelde Info</h5>
            <p>Niet Aangemeld : ${selectedLotingGroup?.aantalNietAangemeld ?? "Onbekend"}</p>
            <p>Deelnemers : ${selectedLotingGroup?.aantalDeelnemers ?? "Onbekend"} </p>
            <p>Afgewezen : ${selectedLotingGroup?.aantalAfgewezen ?? "Onbekend"}</p>
        </div>
    </div>
`;
}

export async function updateLotingGroup(id:string):Promise<void> {
    //Vind ik welke loting group geselecteert is via id
    let selectedLotingGroup = lotingGroups.find(loting => loting.lotingId === id)

    //definieren van dataset en title met nieuwe gegevens van lotingGroup
    let dataSet:number[] = [selectedLotingGroup!.aantalDeelnemers,
                            selectedLotingGroup!.aantalAfgewezen,
                            selectedLotingGroup!.aantalNietAangemeld];
    
    let title:string = selectedLotingGroup!.name
    
    //update van Piechart en groupd details
    await updatePiechart(dataSet,title)
    await loadInLotingGroupDetails(selectedLotingGroup!)
}

export async function startFinalLoting(){
    //doe final loting
    let bitch :string[] | null = await PostRequestIfErrorReturn(`/api/Organizations/startFinalLoting/${GetRecruitmentId()}`)
    
    //als ze null terug geeft is er geen probleem en kan je verder gaan naar Mail platform
    if(bitch == null){
        window.location.href= (`../Mails/${GetRecruitmentId}`)
        return;
    }
    
    /* TODO : Functionaliteit Force loting implementeren */
    
}

export async function fillSelectWithOptions(option:SelectOption,selectElement:HTMLSelectElement):Promise<void> {
    selectElement.insertAdjacentHTML("beforeend", `<option value="${option.value}">${option.text}</option>`)
}