import {PostRequestWithBody} from "../../Modules/RestApi";

const saveButton = document.getElementById("saveTextsBtn") as HTMLButtonElement;

saveButton.addEventListener("click", async (e) => {
    e.preventDefault();
    
    const InputElements = document.querySelectorAll(".loadedInInputs") as NodeListOf<HTMLInputElement>;
    const TextAreaElements = document.querySelectorAll(".loadedInTextArea") as NodeListOf<HTMLTextAreaElement>;
    const page = document.getElementById("currentPage") as HTMLInputElement;
    
    const homePageList : HomePageText[] = [];
    
    InputElements.forEach(input => {
        const nameId :string = input.getAttribute("data-nameId")!;
        
        homePageList.push({
            NameId:nameId,
            Body: input.value,
            Page: page.value,
        })
    })

    TextAreaElements.forEach(input => {
        const nameId = input.getAttribute("data-nameId")!;

        homePageList.push({
            NameId:nameId,
            Body: input.value,
            Page: page.value,
        })
    })
    await PostRequestWithBody(`/api/Admins/UpdateTekst`,homePageList,false)
})


interface HomePageText{
    NameId:string;
    Body:string;
    Page:string;
}