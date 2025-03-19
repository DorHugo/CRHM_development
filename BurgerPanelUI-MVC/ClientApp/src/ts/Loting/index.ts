
interface Groupies{
    DeelgroepNaam: string,
    AantalAangemeld:number,
    AantalNodig:number,
}

//TODO : AL DE QUESTIONGROUPS INLADEN 
//TODO : TERUG KUNNEN LOTEN OP EXTRA VRAGEN CRITERIA



async function main() {
    let recruitmentId = 1;
    const response = await fetch(`api/Lotings/GetQuestionGroups/${recruitmentId}`)
    if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
    }
    
    const questions : Groupies[] = await response.json();
    
}