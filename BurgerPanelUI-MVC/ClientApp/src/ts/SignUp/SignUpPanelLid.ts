
const ja =document.getElementById("ja") as HTMLInputElement;

const voorNaam = document.getElementById("voornaam") as HTMLInputElement;
const achterNaam = document.getElementById("achternaam") as HTMLInputElement;

const email = document.getElementById("email") as HTMLInputElement;
const geboorteDatum = document.getElementById("geboortedatum") as HTMLInputElement;

const form = document.getElementById("formId") as HTMLFormElement;

interface gegevens{
    Meedoen:boolean;
    Voornaam: string;
    Achternaam: string;
    Email: string;
    Geboortedatum: string;
}
form.addEventListener("submit", async (e) => {
    e.preventDefault();
    
    const gegevens:gegevens={
        Meedoen:ja.checked,
        Voornaam: voorNaam.value,
        Achternaam: achterNaam.value,
        Email: email.value,
        Geboortedatum: geboorteDatum.value
    }

    const response = await fetch(`/api/Accounts/AanmakenUser`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(gegevens)
    });
})

//TODO : TOEVEGEN VOOR HET OPHALEN VAN EXTRAQUESTION EN ADDEN OP DE PAGINA
//TODO : HET POSTEN VAN GEKOZEN ANTWOORDEN IN EEN DTO OM OP TE SLAAN

