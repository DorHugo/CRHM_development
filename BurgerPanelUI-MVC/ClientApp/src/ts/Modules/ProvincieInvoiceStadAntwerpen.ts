import {GetRequest} from "./RestApi";

export async function CheckIfGemeenteExist(Gemeente: string):Promise<string> {
    const gemeentes:Gemeentes[] = await GetRequest(`/api/Organizations/GetGemeentes`)
    let gemmeenteCode = "";
    gemeentes.forEach(g =>{
        if(g.Name==Gemeente){
            gemmeenteCode = g.ExternalCode;
        }
    })
    return gemmeenteCode;
}

interface Gemeentes {
    ExternalCode:string;
    Name:string;
}

export async function loadAllGegevens(ExternalCode:string){
    
}