import {addNewDocument, deleteDocument, summarizeDocument} from "../../Modules/VerslagModule";

    const verslagForm = document.getElementById("addVerslagForm") as HTMLFormElement;
    const summarizeButtons = document.querySelectorAll<HTMLButtonElement>(".btn-summarize");

    summarizeButtons.forEach(button => {
        button.addEventListener("click", async (e) => {
            e.preventDefault();
           await summarizeDocument(button);
        });
    });

    verslagForm?.addEventListener("submit", async function (e: SubmitEvent) {
        e.preventDefault();
        await addNewDocument(verslagForm);
    });

    document.querySelectorAll("#btnRemove").forEach(button => {
        button.addEventListener("click", async () => {
            await deleteDocument(button);
        });
    });
