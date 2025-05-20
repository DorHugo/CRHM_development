import {
    changeButtonsVisibility,
    changeText,
    saveText,
    setTextBold, setTextSlant,
    setTextUnderLined
} from "../../Modules/ProjectPaginaModule";
import {Modal} from "bootstrap";

let EditTitleButton = document.getElementById("EditTitleButton") as HTMLButtonElement;
let TitleTekst = document.getElementById("TitleTekst") as HTMLElement;
let EditTitleArea = document.getElementById("EditTitleArea") as HTMLDivElement;

let SaveTitleArea = document.getElementById("SaveTitleArea") as HTMLDivElement;
let SaveTitleButton = document.getElementById("SaveTitleButton") as HTMLButtonElement;
let SaveTitleTekst = document.getElementById("SaveTitleTekst") as HTMLTextAreaElement;

let EditElement = [EditTitleButton, EditTitleArea, TitleTekst];
let SaveElement = [SaveTitleButton, SaveTitleArea,SaveTitleTekst];

EditTitleButton.addEventListener("click", async () => {
    await changeText(TitleTekst.textContent,SaveTitleTekst);
    await changeButtonsVisibility(EditElement);
    await changeButtonsVisibility(SaveElement);

    EditTitleArea.classList.remove("order-1")
    EditTitleArea.classList.add("order-0")

    SaveTitleArea.classList.remove("order-0")
    SaveTitleArea.classList.add("order-1")
})

SaveTitleButton.addEventListener("click", async () => {
    await changeText(SaveTitleTekst.value,TitleTekst);
    await saveText(SaveTitleTekst.value,`${BodyTekst.textContent}`);
    await changeButtonsVisibility(EditElement);
    await changeButtonsVisibility(SaveElement);


    EditTitleArea.classList.remove("order-0")
    EditTitleArea.classList.add("order-1")

    SaveTitleArea.classList.remove("order-1")
    SaveTitleArea.classList.add("order-0")
})


let EditBodyButton = document.getElementById("EditBodyButton") as HTMLButtonElement;
let BodyTekst  = document.getElementById("BodyTekst") as HTMLParagraphElement;

let SaveBodyButton = document.getElementById("SaveBodyButton") as HTMLButtonElement;
let SaveBodyTekst = document.getElementById("SaveBodyTekst") as HTMLTextAreaElement;

let TextBold = document.getElementById("TextBold") as HTMLButtonElement;
let TextUnderlined = document.getElementById("TextUnderlined") as HTMLButtonElement;
let TextSlant = document.getElementById("TextSlant") as HTMLButtonElement;

let TextEditor = [TextBold,TextUnderlined,TextSlant]
let EditBodyTextArea = [EditBodyButton,BodyTekst]
let SaveBodyTextArea = [SaveBodyTekst,SaveBodyButton];

EditBodyButton.addEventListener("click", async () => {
    await changeText(BodyTekst.textContent,SaveBodyTekst);
    await changeButtonsVisibility(EditBodyTextArea);
    await changeButtonsVisibility(SaveBodyTextArea);
    await changeButtonsVisibility(TextEditor);
})

SaveBodyButton.addEventListener("click", async () => {
    await changeText(SaveBodyTekst.value,BodyTekst);
    await saveText(TitleTekst.textContent,`${SaveBodyTekst.value}`);
    await changeButtonsVisibility(EditBodyTextArea);
    await changeButtonsVisibility(SaveBodyTextArea);
    await changeButtonsVisibility(TextEditor);
})

TextBold.addEventListener("click", async () => {
    await setTextBold(SaveBodyTekst);
})

TextUnderlined.addEventListener("click", async () => {
    await setTextUnderLined(SaveBodyTekst)
})

TextSlant.addEventListener("click", async () => {
    await setTextSlant(SaveBodyTekst)
})

document.querySelectorAll('.card.clickable').forEach(card => {
    card.addEventListener('click', (e) => {
        const target = e.currentTarget as HTMLElement;

        const id: string = target.dataset.id!;
        const title = target.dataset.docTitle;
        const releaseDate = target.dataset.docReleasedate;
        const visibility = target.dataset.docVisibility;
        const content = target.dataset.docContent;

        const ViewDocumentVisibilityText = document.getElementById("ViewDocumentVisibilityText") as HTMLElement
        const ViewDocumentTitle = document.getElementById("ViewDocumentTitle") as HTMLElement
        const ViewDocumentReleaseDateHeader = document.getElementById("ViewDocumentReleaseDateHeader") as HTMLElement
        const ViewDocumentBody = document.getElementById("ViewDocumentBody") as HTMLElement

        ViewDocumentTitle.textContent = title + "";
        ViewDocumentBody.textContent = content + "";
        ViewDocumentReleaseDateHeader.textContent = releaseDate + "";
        ViewDocumentVisibilityText.textContent = visibility + "";

        const modalDownloadButton = document.getElementById("modalDownloadVerslag") as HTMLAnchorElement; // Het is een <a> tag nu
        if (modalDownloadButton) {
            const urlTemplate = modalDownloadButton.dataset.downloadUrlTemplate;
            if (urlTemplate) {
                modalDownloadButton.href = urlTemplate.replace('__DOCUMENT_ID_PLACEHOLDER__', id.toString());
                modalDownloadButton.style.display = ''; 
            }
        }
        modalDownloadButton.addEventListener("", async () => {
            const urlTemplate = modalDownloadButton.dataset.downloadUrlTemplate;
            if (urlTemplate) {
                modalDownloadButton.href = urlTemplate.replace(id.toString(),'__DOCUMENT_ID_PLACEHOLDER__');
                modalDownloadButton.style.display = '';
            }
        })
    })
});



