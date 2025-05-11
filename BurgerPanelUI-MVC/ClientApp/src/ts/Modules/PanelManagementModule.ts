import {PostRequestWithBodyAndReturnBody} from "./RestApi";


export async function createNewPanel(topic: string, organizationId: string,table:HTMLTableElement) {
    const panel = await PostRequestWithBodyAndReturnBody(`/Default/api/PanelManagement/AddPanel/${organizationId}`,topic)
    await addNewTableRow(topic, table)
}

export async function addNewTableRow(topic: string,table:HTMLTableElement) {
    table.insertAdjacentHTML('beforeend', `
      <tr>
                    <th${topic}</th>
                    <th>@panel.CurrentPhase</th>
                </tr>`)
}