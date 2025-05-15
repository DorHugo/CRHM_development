import {Modal} from "bootstrap";

const editModalElement = document.getElementById('editModal') as HTMLElement;
const editText = document.getElementById('editText');
const editWeight = document.getElementById('editWeight');

const edit = document.querySelectorAll(".edit") as NodeListOf<HTMLInputElement>;

edit.forEach(edit => {
    edit.addEventListener("click", async (e) => {
        e.preventDefault();

        const editModal = new Modal(editModalElement);
       
    })
    
    edit.addEventListener("change", async (e) => {
        e.preventDefault();
        
        edit.disabled = true;
        console.log(edit.id);
    })
})