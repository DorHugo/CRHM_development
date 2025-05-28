import {DeleteRequest, GetRequest, PostRequestWithBody, RawGetRequest} from "./RestApi";

export async function summarizeDocument(button: HTMLButtonElement) {
    const documentId = button.dataset.id;

    if (!documentId) return;


    const getFileResponse = await RawGetRequest(`/api/Files/GetFile?id=${documentId}`);

    const contentType = getFileResponse.headers.get("Content-Type");
    let extension = "pdf";
    if (contentType?.includes("vnd.openxmlformats-officedocument.wordprocessingml.document")) {
        extension = "docx";
    } else if (contentType === "text/plain") {
        extension = "txt";
    }

    const fileBlob = await getFileResponse.blob();

    const formData = new FormData();
    formData.append("file", fileBlob, `document.${extension}`);

    const uploadResponse = await fetch(`/api/Files/DownloadSummarizedFile`, {
        method: "POST",
        body: formData
    });

    if (!uploadResponse.ok) throw new Error("Fout bij uploaden");

    const summaryBlob = await uploadResponse.blob();
    const downloadUrl = URL.createObjectURL(summaryBlob);

    const a = document.createElement("a");
    a.href = downloadUrl;
    a.download = "samenvatting.txt";
    a.click();

    URL.revokeObjectURL(downloadUrl);
}

export async function deleteDocument(button: Element) {
    const documentId = (button as HTMLElement).getAttribute("data-id");
    const tenantId = (button as HTMLElement).getAttribute("data-tenant");

    if (!documentId) {
        alert("Document ID ontbreekt!");
        return;
    }

    const confirmDelete = confirm("Weet je zeker dat je dit verslag wil verwijderen?");
    if (!confirmDelete) return;
     const response = await DeleteRequest(`/api/Organizations/DeleteDocument/${documentId}`)

    const row = button.closest("tr");
    if (!row) return;

    let opacity = 1;
    let translateX = 0;

    const interval = setInterval(() => {
        opacity -= 0.05;
        translateX -= 2;

        row.style.opacity = opacity.toString();
        row.style.transform = `translateX(${translateX}px)`;
        row.style.transition = "all 0.05s linear";

        if (opacity <= 0) {
            clearInterval(interval);
            row.remove();
        }
    }, 16);
}

export async function addNewDocument(verslagForm: HTMLFormElement) {
    const formData = new FormData(verslagForm);
   
    const panelId = formData.get("PanelId") as string;
    const tenantId = formData.get("TenantId") as string;

    const requiredFields = ["PanelId", "Title", "CreatedAt", "Visibility", "PdfFile"];
    for (const field of requiredFields) {
        if (!formData.get(field) || formData.get(field)?.toString().trim() === "") {
            alert(`Veld '${field}' is verplicht.`);
            return;
        }
    }

    try {
        const tenantPath = tenantId ? `/${tenantId}` : '';
        const response = await fetch(`${tenantPath}/api/Organizations/AddDocument/${panelId}`, {
            method: "POST",
            body: formData
        });

        if (response.ok) {
            location.reload();
        } else {
            const errorText = await response.text();
            alert("Er ging iets mis bij het toevoegen: " + errorText);
        }
    } catch (error) {
        console.error("Netwerkfout of server niet bereikbaar:", error);
        alert("Netwerkfout of server niet bereikbaar.");
    }


}