const l=document.getElementById("recruitmentsi"),m=document.getElementById("codes");addEventListener("DOMContentLoaded",async e=>{e.preventDefault(),u()});let t=0;async function u(){const e=await fetch(`/api/Organization/GetCodes/${l.value}`);if(e.status===200){const s=await e.json();for(const n of s){m.insertAdjacentHTML("beforeend",`
            <div class="card" >
                    <label>${n}</label>
                    <input type="button" name="${n}" value="Press Here to make Qr code" id="${t}">  
            </div>
            `);const o=document.getElementById(`${t}`);o.addEventListener("click",async()=>{let d=o.name;const c=await fetch(`/api/Accounts/qrcode/${d}`);if(!c.ok){console.error("Failed to fetch QR code");return}const i=await c.blob(),r=URL.createObjectURL(i),a=document.getElementById("qrCodeImage");a.src=r,a.style.display="block"}),t++}}}
//# sourceMappingURL=Codes.entry.js.map
