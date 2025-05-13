document.addEventListener("DOMContentLoaded", () => {
    const facilitationForm = document.getElementById("addFacilitationForm") as HTMLFormElement;
    const organizationIdInput = document.getElementById("OrganizationId") as HTMLInputElement;
    
    facilitationForm.addEventListener("submit", async function (e: SubmitEvent) {
        e.preventDefault();

        const formData = new FormData(facilitationForm);
        const organizationId = organizationIdInput?.value?.trim();
        if (!organizationId) {
            alert("OrganizationId ontbreekt!");
            return;
        }

        const dto = {
            OrganizationId: organizationId as string,
            PanelName: formData.get("Panel") as string,
            Date: formData.get("Date") as string,
            Duration: formData.get("Duration") as string,
            MeetingType: formData.get("MeetingType") as string
        };

        console.log("organizationId in JS:", organizationId);
        
        try {
            const response = await fetch(`/api/PanelManagement/AddFacilitation/${organizationId}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(dto)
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
    });

    document.querySelectorAll("#btnRemove").forEach(button => {
        button.addEventListener("click", async () => {
            const facilitationId = (button as HTMLElement).getAttribute("data-id");

            if (!facilitationId) {
                alert("Facilitation ID ontbreekt!");
                return;
            }

            const confirmDelete = confirm("Weet je zeker dat je deze facilitation wil verwijderen?");
            if (!confirmDelete) return;
            
            const tenantId = document.getElementById("TenantId") as HTMLInputElement
            
            try {
                const response = await fetch(`/${tenantId.value}/api/PanelManagement/DeleteFacilitation/${facilitationId}`, {
                    method: "DELETE"
                });

                if (response.ok) {
                    alert("Facilitation succesvol verwijderd.");
                    location.reload();
                } else {
                    const errorText = await response.text();
                    console.log(errorText);
                    alert("Verwijderen mislukt: " + errorText);
                }
            } catch (error) {
                console.error("Netwerkfout of server niet bereikbaar:", error);
                alert("Netwerkfout of server niet bereikbaar.");
            }
        });
    });

})
