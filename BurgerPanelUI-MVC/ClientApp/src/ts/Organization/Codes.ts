const recruitmentsi = document.getElementById("recruitmentsi") as HTMLInputElement;
const map = document.getElementById("codes") as HTMLInputElement;

addEventListener("DOMContentLoaded", async (e) => {
    e.preventDefault();
    
    GetCodes();
})

let i = 0;
async function GetCodes() {
    const response = await fetch(`/api/Organization/GetCodes/${recruitmentsi.value}`);
    if (response.status === 200) {
        const data : string[] = await response.json();
        for (const dat of data) {
            map.insertAdjacentHTML('beforeend', `
            <div class="card" >
                    <label>${dat}</label>
                    <input type="button" name="${dat}" value="Press Here to make Qr code" id="${i}">  
            </div>
            `);
            const get = document.getElementById(`${i}`) as HTMLInputElement;
            get.addEventListener("click", async () => {
                let code = get.name
                const response = await fetch(`/api/Accounts/qrcode/${code}`);
                if (!response.ok) {
                    console.error("Failed to fetch QR code");
                    return;
                }

                const blob = await response.blob(); // Convert response to a Blob
                const imageUrl = URL.createObjectURL(blob); // Create a URL for the image

// Set the image source in an <img> tag
                const imgElement = document.getElementById("qrCodeImage") as HTMLImageElement;
                imgElement.src = imageUrl;
                imgElement.style.display = "block";
            })
            i++;
        }
    }
}