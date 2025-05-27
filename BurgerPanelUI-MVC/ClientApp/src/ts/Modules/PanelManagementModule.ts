import {PostRequestWithBody} from "./RestApi";


export async function createNewPanel(topic: string, organizationId: string, table: HTMLTableElement) {
    await PostRequestWithBody(`/api/PanelManagement/AddPanel/${organizationId}`, topic, false)
    await addNewTableRow(topic, table)
}

export async function addNewTableRow(topic: string, table: HTMLTableElement) {
    table.insertAdjacentHTML('beforeend', `
      <tr>
                    <th${topic}</th>
                    <th></th>
               
                </tr>`)
}