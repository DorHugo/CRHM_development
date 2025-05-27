import {PostRequestWithBody} from "../../Modules/RestApi";

const openModal = document.getElementById('WijzigVraag') as HTMLElement;

openModal.addEventListener('show.bs.modal', async (event) => {
    const questionText = document.getElementById('questionText') as HTMLInputElement;
    const organizationQuestionId = document.getElementById('OrganizationQuestionId') as HTMLInputElement;
    
    const triggerElement = (event as any).relatedTarget as HTMLElement;

    organizationQuestionId.value = triggerElement.dataset.questionId!;
    questionText.value = triggerElement.dataset.questionText!;

    const options: OrganizationOption[] = JSON.parse(triggerElement.dataset.options!);
    
    
    options.forEach((option,index) => {
        const optionInput = document.getElementById(`option${index}Text`) as HTMLInputElement;
        const optionWeight = document.getElementById(`option${index}Weight`) as HTMLInputElement;

        optionInput.value = option.OptionText.toString();
        optionWeight.value = option.Weight.toString();
        optionInput.name = option.OptionId.toString();

    })
})

const submitModal = document.getElementById('submitModal') as HTMLElement;

submitModal.addEventListener('click', async (event) => {
    event.preventDefault();
    
    let options:OrganizationOption[] = []
    
    for(let i = 0; i < 4; i++ ) {
        const optionWeight = document.getElementById(`option${i}Weight`) as HTMLInputElement;
        const weight = Number(optionWeight.value);
        
        if( !optionWeight.validity.valid || weight > 3) {
            alert("Een optie mag niet meer dan 3 weight hebben en moet een Nummer zijn!");
            return;
        }
        const optionInput = document.getElementById(`option${i}Text`) as HTMLInputElement;
        options.push({
            OptionText: optionInput.value,
            OptionId: optionInput.name,
            Weight:optionWeight.value
        })
    }
    const questionText = document.getElementById('questionText') as HTMLInputElement;
    const organizationQuestionId = document.getElementById('OrganizationQuestionId') as HTMLInputElement;
    
    let updateOrganizationQuestion:OrganizationQuestion = {
        Id:organizationQuestionId.value,
        QuestionText:questionText.value,
        Options:options,
    }
    
    await PostRequestWithBody("/api/Admins/UpdateQuestionnaire",updateOrganizationQuestion,false);
})

export interface OrganizationQuestion {
    Id:string;
    QuestionText:string;
    Options?:OrganizationOption[];
}

export interface OrganizationOption {
    OptionId: string;
    OptionText: string;
    Weight: string;
}

