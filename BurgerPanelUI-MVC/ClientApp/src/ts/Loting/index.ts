
interface Groupies{
    DeelgroepNaam: string,
    AantalAangemeld:number,
    AantalNodig:number,
}

//TODO : AL DE QUESTIONGROUPS INLADEN 
//TODO : TERUG KUNNEN LOTEN OP EXTRA VRAGEN CRITERIA

addEventListener("DOMContentLoaded", async (e) => {
    e.preventDefault();
    main();
})


async function main() {
    let recruitmentId = document.getElementById("recruitmentId") as HTMLInputElement;
    const response = await fetch(`/api/Lo`, {
        method: 'POST'
    });
    if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
    }
    
    const questions : Groupies[] = await response.json();
    
}