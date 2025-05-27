import {GetRequest} from "./RestApi";

export async function CheckIfGemeenteExist(Gemeente: string): Promise<string> {
    const gemeentes: Gemeentes[] = await GetRequest(`/api/Organizations/GetGemeentes`)
    let gemmeenteCode = "";
    gemeentes.forEach(g => {
        if (g.Name == Gemeente) {
            gemmeenteCode = g.ExternalCode;
        }
    })
    return gemmeenteCode;
}

interface Gemeentes {
    ExternalCode: string;
    Name: string;
}

export async function GetGroteGemeente(ExternalCode: string) {
    const grote: number = await GetRequest(`/api/Organizations/GetGroteGemeente/${ExternalCode}`);
    const groteGemeente = document.getElementById("GroteGemeente") as HTMLInputElement;
    groteGemeente.value = grote + "";
    return grote;
}

