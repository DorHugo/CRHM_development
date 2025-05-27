import {setupLotingPage, startFinalLoting, startForceFinalLoting, updateLotingGroup} from "../../Modules/LotingModule";

setupLotingPage();


const questionGroups = document.querySelectorAll('.QuestionGroupsBlocks') as NodeListOf<HTMLElement>;
questionGroups.forEach(questionGroup => {
    questionGroup.addEventListener('click', async (e) => {
        e.preventDefault();

        const lotingId = questionGroup.dataset.lotingId!;
        await updateLotingGroup(lotingId);
    })
})


const finalLotingButton = document.getElementById("FinalLoting") as HTMLButtonElement;
finalLotingButton.addEventListener("click", async (e) => {
    e.preventDefault()
    await startFinalLoting();
})

const ForceFinalLotingButton = document.getElementById("ForceFinalLotingButton") as HTMLButtonElement;
ForceFinalLotingButton.addEventListener("click", async (e) => {
    e.preventDefault()
    await startForceFinalLoting();
    window.location.reload();
})

