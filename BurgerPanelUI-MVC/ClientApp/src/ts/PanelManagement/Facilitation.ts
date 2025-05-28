document.addEventListener("DOMContentLoaded", () => {
    const facilitationForm = document.getElementById("addFacilitationForm") as HTMLFormElement;
    const organizationIdInput = document.getElementById("OrganizationId") as HTMLInputElement;
    const meetingTypeSelect = document.getElementById('meetingType') as HTMLSelectElement;
    const physicalFields = document.getElementById('physicalFields') as HTMLElement;
    const locationModal = document.getElementById('locationModal') as HTMLFormElement;


    facilitationForm.addEventListener("submit", async function (e: SubmitEvent) {
        e.preventDefault();

        const formData = new FormData(facilitationForm);
        const organizationId = organizationIdInput?.value?.trim();
        if (!organizationId) {
            alert("OrganizationId ontbreekt!");
            return;
        }
        const duration = formData.get("Duration")!
        const dto: any = {
            OrganizationId: organizationId,
            PanelName: formData.get("Panel"),
            Date: formData.get("Date"),
            Duration: Number(duration),
            MeetingType: formData.get("MeetingType")
        };

        if (dto.MeetingType === "Fysiek") {
            dto.NameMeetingRoom = formData.get("RoomName");
            dto.MeetingRoomCapacity = formData.get("Capacity");
            dto.NameBuildingComplex = formData.get("ComplexName");
        }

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


    meetingTypeSelect?.addEventListener('change', function () {
        if (physicalFields == null) {
            return;
        }
        if (meetingTypeSelect.value === 'Fysiek') {
            physicalFields.style.display = 'block';
            physicalFields.querySelectorAll('input').forEach(input => input.required = true);
        } else {
            physicalFields.style.display = 'none';
            physicalFields.querySelectorAll('input').forEach(input => input.required = false);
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

            try {
                const response = await fetch(`/api/PanelManagement/DeleteFacilitation/${facilitationId}`, {
                    method: "DELETE"
                });

                if (response.ok) {
                    alert("Facilitation succesvol verwijderd.");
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
    locationModal.addEventListener('show.bs.modal', function (event: Event) {
        const triggerButton = (event as any).relatedTarget as HTMLElement;

        if (!triggerButton) return;

        const room = triggerButton.getAttribute('data-room');
        const capacity = triggerButton.getAttribute('data-capacity');
        const complex = triggerButton.getAttribute('data-complex');

        const roomSpan = document.getElementById('modalRoomName');
        const capacitySpan = document.getElementById('modalRoomCapacity');
        const complexSpan = document.getElementById('modalBuildingComplex');

        if (roomSpan) roomSpan.textContent = room || 'Onbekend';
        if (capacitySpan) capacitySpan.textContent = capacity || 'Onbekend';
        if (complexSpan) complexSpan.textContent = complex || 'Onbekend';
    });
});
