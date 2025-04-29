const recommendationForm = document.getElementById("addRecommendationForm") as HTMLFormElement;

recommendationForm?.addEventListener("submit", async function (e: SubmitEvent) {
    e.preventDefault();

    const formData = new FormData(recommendationForm);
    const panelId = formData.get("PanelId")?.toString().trim();
    const panelName = recommendationForm.querySelector<HTMLSelectElement>("select[name='PanelId']")?.selectedOptions[0]?.text;

    const requiredFields = ["PanelId", "Title", "Description", "DueDate"];
    for (const field of requiredFields) {
        if (!formData.get(field) || formData.get(field)?.toString().trim() === "") {
            alert(`Veld '${field}' is verplicht.`);
            return;
        }
    }

    const dto = {
        Title: formData.get("Title"),
        Description: formData.get("Description"),
        DueDate: formData.get("DueDate"),
        PanelId: panelId,
        PanelName: panelName
    };

    try {
        const response = await fetch(`/api/PanelManagement/AddRecommendation/${panelId}`, {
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

