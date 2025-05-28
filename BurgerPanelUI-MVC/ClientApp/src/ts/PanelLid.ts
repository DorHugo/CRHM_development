// Document Modal
import "../scss/PanelLidDashboard.scss"

const documentModal = document.getElementById('documentModal');
if (documentModal) {
    documentModal.addEventListener('show.bs.modal', function (event) {
        const button = (event as any).relatedTarget as HTMLElement;
        document.getElementById('documentModalTitle')!.textContent = button.getAttribute('data-title');
        document.getElementById('documentModalDate')!.textContent = button.getAttribute('data-date');
        document.getElementById('documentModalContent')!.textContent = button.getAttribute('data-content');
    });
}

// Announcement Modal
const announcementModal = document.getElementById('announcementModal');
if (announcementModal) {
    announcementModal.addEventListener('show.bs.modal', function (event) {
        const button = (event as any).relatedTarget as HTMLElement;
        document.getElementById('announcementModalTitle')!.textContent = button.getAttribute('data-title');
        document.getElementById('announcementModalDate')!.textContent = button.getAttribute('data-date');
        document.getElementById('announcementModalMessage')!.textContent = button.getAttribute('data-message');
    });
}

// Facilitation Modal
const facilitationModal = document.getElementById('facilitationModal');
if (facilitationModal) {
    facilitationModal.addEventListener('show.bs.modal', function (event) {
        const button = (event as any).relatedTarget as HTMLElement;

        document.getElementById('facilitationModalTitle')!.textContent = button.getAttribute('data-title');
        document.getElementById('facilitationModalDate')!.textContent = button.getAttribute('data-date');
        document.getElementById('facilitationModalDuration')!.textContent = button.getAttribute('data-duration');
        document.getElementById('facilitationModalType')!.textContent = button.getAttribute('data-type');

        const room = button.getAttribute('data-room');
        const capacity = button.getAttribute('data-capacity');
        const building = button.getAttribute('data-building');

        document.getElementById('facilitationModalRoom')!.textContent = room ? `Zaal: ${room}` : '';
        document.getElementById('facilitationModalCapacity')!.textContent = capacity ? `Capaciteit: ${capacity} personen` : '';
        document.getElementById('facilitationModalBuilding')!.textContent = building ? `Gebouw: ${building}` : '';

        document.getElementById('facilitationLocationInfo')!.style.display =
            (room || capacity || building) ? 'block' : 'none';
    });
}