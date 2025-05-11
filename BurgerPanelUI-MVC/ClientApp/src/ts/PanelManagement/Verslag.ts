document.addEventListener("DOMContentLoaded", () => {
    const verslagForm = document.getElementById("addVerslagForm") as HTMLFormElement;
    const summarizeButtons = document.querySelectorAll<HTMLButtonElement>(".btn-summarize");

    summarizeButtons.forEach(button => {
        button.addEventListener("click", async () => {
            const documentId = button.dataset.id;
            const tenantId = button.dataset.tenant;
            if (!documentId) return;

            try {
                const tenantPath = tenantId ? `/${tenantId}` : '';
                const getFileResponse = await fetch(`${tenantPath}/Files/GetFile?id=${documentId}`);
                if (!getFileResponse.ok) throw new Error("Kon het document niet ophalen");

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

                const uploadResponse = await fetch(`${tenantPath}/Files/UploadFile`, {
                    method: "POST",
                    body: formData
                });

                if (!uploadResponse.ok) throw new Error("Fout bij uploaden");

                const json = await uploadResponse.json();
                alert("Samenvatting succesvol:\n" + JSON.stringify(json.response, null, 2));
            } catch (error) {
                alert("Fout: " + error);
                console.error(error);
            }
        });
    });

    verslagForm?.addEventListener("submit", async function (e: SubmitEvent) {
        e.preventDefault();
    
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
    
        console.log("FormData inhoud:");
        for (const pair of formData.entries()) {
            console.log(`${pair[0]}:`, pair[1]);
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
                console.log(errorText);
                alert("Er ging iets mis bij het toevoegen: " + errorText);
            }
        } catch (error) {
            console.error("Netwerkfout of server niet bereikbaar:", error);
            alert("Netwerkfout of server niet bereikbaar.");
        }
    });
    

    document.querySelectorAll("#btnRemove").forEach(button => {
        button.addEventListener("click", async () => {
            const documentId = (button as HTMLElement).getAttribute("data-id");
            const tenantId = (button as HTMLElement).getAttribute("data-tenant");

            if (!documentId) {
                alert("Document ID ontbreekt!");
                return;
            }

            const confirmDelete = confirm("Weet je zeker dat je dit verslag wil verwijderen?");
            if (!confirmDelete) return;

            try {
                const tenantPath = tenantId ? `/${tenantId}` : '';
                const response = await fetch(`${tenantPath}/api/Organizations/DeleteDocument/${documentId}`, {
                    method: "DELETE"
                });

                if (response.ok) {
                    alert("Verslag succesvol verwijderd.");
                    location.reload();
                } else {
                    const errorText = await response.text();
                    alert("Verwijderen mislukt: " + errorText);
                }
            } catch (error) {
                console.error("Netwerkfout of server niet bereikbaar:", error);
                alert("Netwerkfout of server niet bereikbaar.");
            }
        });
    });
});