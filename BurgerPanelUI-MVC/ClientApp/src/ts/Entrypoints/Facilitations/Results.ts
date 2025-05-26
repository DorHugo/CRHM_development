import {PostRequest, PostRequestWithBody} from "../../Modules/RestApi";

const modal = document.getElementById('conclusionModal');

if(modal)
{
    modal.addEventListener('show.bs.modal', function (event) {
        const button = (event as any).relatedTarget as HTMLElement;
        const recommendationId = button.getAttribute('data-recommendation-id');
        const panelId = button.getAttribute('data-panel-id');
        console.log(panelId);
        console.log(recommendationId);


        const saveConclusionButton = document.getElementById("saveConclusionButton");
        if(saveConclusionButton) {
            saveConclusionButton.addEventListener("click",async (e) => {
                e.preventDefault();
                const conclusion = document.getElementById('conclusionText') as HTMLInputElement;
                await PostRequest(`/api/PanelManagement/UpdateConclusionRecommendation/${recommendationId}/${panelId}/${conclusion.value}`)
            })
        }
    });}

