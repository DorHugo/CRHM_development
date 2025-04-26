import {Modal} from "bootstrap";
import {RecruitmentViewModel} from "./QuestionGroup";


const SubmitRecruitment = document.getElementById("SubmitRecruitment") as HTMLButtonElement;
const recruitmentId = document.getElementById("recruitmentId") as HTMLInputElement;


SubmitRecruitment.addEventListener("click", async () => {
    let loadingScreen = document.getElementById("loadingModal") as HTMLElement;
    const loadingModal = new Modal(loadingScreen);
    loadingModal.show(); 
    
    let gemeente = document.getElementById("Gemeente") as HTMLInputElement;
    let Size = document.getElementById("AantalDeelnemers") as HTMLInputElement;

    const body:RecruitmentViewModel = {
        gemeente: gemeente.value,
        sizeOfRecruitment: parseInt(Size.value),
        recruitmentId: recruitmentId.value,
    };

    const response = await fetch(`/api/Organizations/finishRekruitment`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(body)
    });
    
    window.location.href = (`../Codes`)
});