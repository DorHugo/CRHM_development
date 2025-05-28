import * as bootstrap from "bootstrap";
import {GetPanelId} from "../../Modules/IdModules";


document.addEventListener("DOMContentLoaded", () => {
    const recommendationForm = document.getElementById("addRecommendationForm") as HTMLFormElement;
    const voteForm = document.getElementById("voteForm") as HTMLFormElement;
    const settingsForm = document.getElementById("settingsForm") as HTMLFormElement;
    const btnViewVotes = document.getElementById("btnViewVotes") as HTMLButtonElement;
    const btnSaveSettings = document.getElementById("btnUpdateSettings") as HTMLButtonElement;

    recommendationForm?.addEventListener("submit", async function (e: SubmitEvent) {
        e.preventDefault();

        const formData = new FormData(recommendationForm);
        const panelId = formData.get("PanelId")?.toString().trim();
        const panelName = recommendationForm.querySelector<HTMLSelectElement>("select[name='PanelId']")?.selectedOptions[0]?.text;

        const requiredFields = ["PanelId", "Title", "Description", "DueDate", "Visibility"];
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
            PanelName: panelName,
            Visibility: formData.get("Visibility")?.toString()
        };


        try {
            const response = await fetch(`/api/PanelManagement/AddRecommendation`, {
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

    document.querySelectorAll<HTMLButtonElement>("#btnRemove").forEach(button => {
        button.addEventListener("click", async () => {
            const documentId = button.getAttribute("data-id");

            if (!documentId) {
                alert("Recommendation ID ontbreekt!");
                return;
            }

            const confirmDelete = confirm("Weet je zeker dat je dit verslag wil verwijderen?");
            if (!confirmDelete) return;

            try {
                const response = await fetch(`/api/PanelManagement/RemoveRecommendationAsync/${documentId}`, {
                    method: "DELETE"
                });

                if (response.ok) {
                    alert("Recommendation succesvol verwijderd.");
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
    document.querySelectorAll<HTMLButtonElement>("#btnBekijk").forEach(button => {
        button.addEventListener("click", async () => {
            const recId = button.getAttribute("data-id");
            if (!recId) {
                alert("Recommendation ID ontbreekt!");
                return;
            }

            try {
                const response = await fetch(`/PanelManagement/Details/${recId}`, {
                    method: "GET"
                });

                if (!response.ok) {
                    throw new Error(`HTTP-fout: ${response.status}`);
                }

                const html = await response.text();
                const modalBody = document.querySelector("#detailsModalBody");
                if (modalBody) {
                    modalBody.innerHTML = html;
                    try {
                        const modal = new bootstrap.Modal(document.getElementById('detailsModal')!);
                        modal.show();
                    } catch (modalError) {
                        if (!(modalError instanceof ReferenceError)) {
                            throw modalError;
                        }
                        console.warn("Bootstrap is niet geladen; modal niet getoond.");
                    }
                }

            } catch (error) {
                console.error("Netwerkfout of server niet bereikbaar:", error);
                alert("Netwerkfout of server niet bereikbaar.");
            }
        });
    });
    document.querySelectorAll<HTMLButtonElement>("#btnVote").forEach(button => {
        button.addEventListener("click", () => {
            const recId = button.getAttribute("data-id");
            if (!recId) {
                alert("Recommendation ID ontbreekt!");
                return;
            }
            window.location.href = `/PanelManagement/Voting/${recId}`;
        });
    });

    voteForm?.addEventListener("submit", async function (e: SubmitEvent) {
        e.preventDefault();

        const formData = new FormData(voteForm);
        const recId = formData.get("RecommendationId")?.toString();
        const voted = formData.get("Voted")?.toString();
        const commentaar = formData.get("Commentaar")?.toString().trim();

        if (!recId || !voted) {
            alert("Maak een keuze voordat je stemt.");
            return;
        }

        const dto = {
            Voted: voted,
            Comment: commentaar || null
        };

        try {
            const response = await fetch(`/api/PanelManagement/AddVote/${recId}`, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(dto)
            });
            const panelId = document.getElementById("PanelId") as HTMLInputElement;
            if (response.ok) {
                alert("Je stem is succesvol geregistreerd.");
                window.location.href = `/PanelManagement/RecommendationPage?panelId=${panelId.value}`;
            } else {
                const errorText = await response.text();
                alert("Stemmen mislukt: " + errorText);
            }
        } catch (error) {
            console.error("Netwerkfout of server niet bereikbaar:", error);
            alert("Netwerkfout of server niet bereikbaar.");
        }
    });


    document.querySelectorAll<HTMLButtonElement>("#btnSettings").forEach(button => {
        button.addEventListener("click", () => {
            const recId = button.getAttribute("data-id");
            if (!recId) {
                alert("Recommendation ID ontbreekt!");
                return;
            }
            window.location.href = `/PanelManagement/Settings/${recId}`;
        });
    });

    btnSaveSettings?.addEventListener("click", async () => {
        const formData = new FormData(settingsForm);
        const recommendationId = formData.get("RecommendationId")?.toString();
        const visibility = formData.get("Visibility")?.toString();
        const dueDate = formData.get("DueDate")?.toString();

        if (!recommendationId || !visibility || !dueDate) {
            alert("Alle velden zijn verplicht.");
            return;
        }

        const dto = {
            RecommendationId: recommendationId,
            Visibility: visibility,
            DueDate: dueDate
        };

        try {
            const response = await fetch("/api/PanelManagement/UpdateSettings", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(dto)
            });
            const panelId = document.getElementById("PanelId") as HTMLInputElement;

            if (response.ok) {
                alert("Instellingen succesvol opgeslagen.");
                const tenant = window.location.pathname.split('/')[1];
                window.location.href = `/${tenant}/PanelManagement/RecommendationPage?panelId=${panelId.value}`;
            } else {
                const errorText = await response.text();
                alert("Opslaan mislukt: " + errorText);
            }
        } catch (error) {
            console.error("Netwerkfout of server niet bereikbaar:", error);
            alert("Netwerkfout of server niet bereikbaar.");
        }
    });
    btnViewVotes?.addEventListener("click", () => {
        const recId = btnViewVotes.getAttribute("data-rec-id");
        if (!recId) return;

        const modalElement = document.getElementById('votesModal') as HTMLElement;
        const modalBody = document.getElementById('votesModalBody') as HTMLElement;

        if (!modalElement || !modalBody) {
            console.error("Modal-elementen niet gevonden.");
            return;
        }

        modalBody.innerHTML = "<p>Laden...</p>";

        fetch(`/api/PanelManagement/GetVotes/${recId}`)
            .then(response => {
                if (!response.ok) throw new Error("Fout bij ophalen van stemmen.");
                return response.text();
            })
            .then(html => {
                modalBody.innerHTML = html;

                const modal = new bootstrap.Modal(modalElement);
                modal.show();
            })
            .catch(error => {
                console.error("Fout bij ophalen van stemmen:", error);
                modalBody.innerHTML = `<div class="alert alert-danger">${error.message}</div>`;
            });
    });
});
