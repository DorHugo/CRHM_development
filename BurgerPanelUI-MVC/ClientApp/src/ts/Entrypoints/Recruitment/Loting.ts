import {setupLotingPage, startFinalLoting, updateLotingGroup} from "../../Modules/LotingModule";

setupLotingPage();

let LotingGroups = document.getElementById("LotingGroups") as HTMLSelectElement;
LotingGroups.addEventListener("change", async (e) => {
    e.preventDefault();
    await updateLotingGroup(LotingGroups.value)
})

let finalLotingButton = document.getElementById("FinalLoting") as HTMLButtonElement;
finalLotingButton.addEventListener("click", async (e) => {
    e.preventDefault()
    await startFinalLoting();    
})

