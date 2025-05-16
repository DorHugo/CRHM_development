import {PostRequest} from "./RestApi";

export async function CheckIfGemeenteExist(Gemeente: string, tenantId: string) {
    const gemeenteCode = await PostRequest(`/${tenantId}/api/ProvincieCijfers/CheckAlsGemeenteBestaat/${Gemeente}`)
    console.log(gemeenteCode)
}