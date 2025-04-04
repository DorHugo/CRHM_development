const recruitmentsi = document.getElementById("recruitmentsi") as HTMLInputElement;
const map = document.getElementById("codes") as HTMLInputElement;

// Create simple modal
const modal = document.createElement('div');
modal.innerHTML = `
<div id="qrModal" style="display:none;position:fixed;top:0;left:0;width:100%;height:100%;background:rgba(0,0,0,0.8);z-index:1000;justify-content:center;align-items:center;">
  <div style="background:white;padding:20px;border-radius:8px;max-width:90%;max-height:90%;">
    <div style="display:flex;justify-content:space-between;margin-bottom:10px;">
      <h5>QR Code</h5>
      <button id="closeModal" style="background:none;border:none;font-size:1.5rem;">&times;</button>
    </div>
    <div style="overflow:auto;">
      <img id="enlargedQr" src="" style="max-width:100%;max-height:70vh;">
    </div>
  </div>
</div>`;
document.body.appendChild(modal);

// Close modal handler
document.getElementById('closeModal')?.addEventListener('click', () => {
    modal.style.display = 'none';
});

addEventListener("DOMContentLoaded", async (e) => {
    e.preventDefault();

    // Add headers row first
    map.insertAdjacentHTML('beforeend', `
        <div class="row mb-2 fw-bold border-bottom pb-2">
            <div class="col">Code</div>
            <div class="col">Question Group</div>
            <div class="col">QR Code</div>
        </div>
    `);

    GetCodes();
});

let i = 0;
async function GetCodes() {
    const response = await fetch(`/api/Organizations/GetCodes/${recruitmentsi.value}`);
    if (response.status === 200) {
        const data: string[] = await response.json();
        for (const dat of data) {
            const qrId = `qr-${i}`;

            map.insertAdjacentHTML('beforeend', `
            <div class="row mb-2 border-bottom pb-2 align-items-center">
                <div class="col">
                    <span>${dat}</span>
                </div>
                <div class="col">
                    <span></span>
                </div>
                <div class="col">
                    <img id="${qrId}" class="qr-mini" style="width:50px;height:50px;cursor:pointer;" alt="QR Code">
                </div>
            </div>
            `);

            const qrResponse = await fetch(`/api/Accounts/qrcode/${dat}`);
            if (qrResponse.ok) {
                const blob = await qrResponse.blob();
                const imageUrl = URL.createObjectURL(blob);
                const imgElement = document.getElementById(qrId) as HTMLImageElement;
                imgElement.src = imageUrl;

                imgElement.addEventListener('click', () => {
                    const enlargedImg = document.getElementById('enlargedQr') as HTMLImageElement;
                    enlargedImg.src = imageUrl;
                    const modal = document.getElementById('qrModal') as HTMLDivElement;
                    modal.style.display = 'flex';
                });
            }

            i++;
        }
    }
}