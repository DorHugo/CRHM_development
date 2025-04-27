let panelId = document.getElementById("panelId") as HTMLInputElement;

let EditTitleButton = document.getElementById("EditTitleButton") as HTMLButtonElement;
let TitleTekst = document.getElementById("TitleTekst") as HTMLElement;
let EditTitleArea = document.getElementById("EditTitleArea") as HTMLDivElement;

let SaveTitleArea = document.getElementById("SaveTitleArea") as HTMLDivElement;
let SaveTitleButton = document.getElementById("SaveTitleButton") as HTMLButtonElement;
let SaveTitleTekst = document.getElementById("SaveTitleTekst") as HTMLTextAreaElement;

EditTitleButton.addEventListener("click", function (e) {
    if (TitleTekst.textContent != null) {
        SaveTitleTekst.value = TitleTekst.textContent
    }

    EditTitleArea.classList.remove("order-1")
    EditTitleArea.classList.add("order-0")

    SaveTitleArea.classList.remove("order-0")
    SaveTitleArea.classList.add("order-1")

    SaveTitleArea.hidden = false;
    SaveTitleButton.hidden = false;
    SaveTitleTekst.hidden = false;

    EditTitleArea.hidden = true;
    TitleTekst.hidden = true;
    EditTitleButton.hidden = true;
})

SaveTitleButton.addEventListener("click", async() => {
    let info :ProjectPaginaViewModel ={
        panelId:panelId.value,
        title:SaveTitleTekst.value,
        description: BodyTekst.textContent+" ",
    }
    
    
    const response = await fetch(`/api/Organizations/UpdateProjectPagine`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(info)
    });
    
    if (SaveTitleTekst.value != null) {
        TitleTekst.textContent = SaveTitleTekst.value
    }

    EditTitleArea.classList.remove("order-0")
    EditTitleArea.classList.add("order-1")

    SaveTitleArea.classList.remove("order-1")
    SaveTitleArea.classList.add("order-0")
    
    SaveTitleArea.hidden = true;
    SaveTitleButton.hidden = true;
    SaveTitleTekst.hidden = true;

    EditTitleArea.hidden = false;
    TitleTekst.hidden = false;
    EditTitleButton.hidden = false;
    
})

let EditBodyButton = document.getElementById("EditBodyButton") as HTMLButtonElement;
let BodyTekst  = document.getElementById("BodyTekst") as HTMLElement;

let SaveBodyButton = document.getElementById("SaveBodyButton") as HTMLButtonElement;
let SaveBodyTekst = document.getElementById("SaveBodyTekst") as HTMLTextAreaElement;

EditBodyButton.addEventListener("click", function (e) {
    if (BodyTekst.textContent != null) {
        SaveBodyTekst.value = BodyTekst.textContent
    }

    EditBodyButton.hidden = true;
    BodyTekst.hidden = true;

    SaveBodyButton.hidden = false;
    SaveBodyTekst.hidden = false;
})

SaveBodyButton.addEventListener("click", async (e) => {
    let info :ProjectPaginaViewModel ={
        panelId:panelId.value,
        title:TitleTekst.textContent+"",
        description: SaveBodyTekst.value
    }


    const response = await fetch(`/api/Organizations/UpdateProjectPagine`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(info)
    });
    
    if (SaveBodyTekst.textContent != null) {
        BodyTekst.textContent = SaveBodyTekst.value
    }
    EditBodyButton.hidden = false;
    BodyTekst.hidden = false;

    SaveBodyButton.hidden = true;
    SaveBodyTekst.hidden = true;
})


interface ProjectPaginaViewModel {
    title?: string;
    description?: string;
    panelId: string;
}