const b=document.getElementById("recruitmentsi"),l=document.getElementById("codes"),t=document.createElement("div");t.innerHTML=`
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
</div>`;document.body.appendChild(t);var c;(c=document.getElementById("closeModal"))==null||c.addEventListener("click",()=>{t.style.display="none"});addEventListener("DOMContentLoaded",async e=>{e.preventDefault(),l.insertAdjacentHTML("beforeend",`
        <div class="row mb-2 fw-bold border-bottom pb-2">
            <div class="col">Code</div>
            <div class="col">Question Group</div>
            <div class="col">QR Code</div>
        </div>
    `),g()});let a=0;async function g(){const e=await fetch(`/api/Organizations/GetCodes/${b.value}`);if(e.status===200){const r=await e.json();for(const d of r){const n=`qr-${a}`;l.insertAdjacentHTML("beforeend",`
            <div class="row mb-2 border-bottom pb-2 align-items-center">
                <div class="col">
                    <span>${d}</span>
                </div>
                <div class="col">
                    <span></span>
                </div>
                <div class="col">
                    <img id="${n}" class="qr-mini" style="width:50px;height:50px;cursor:pointer;" alt="QR Code">
                </div>
            </div>
            `);const o=await fetch(`/api/Accounts/qrcode/${d}`);if(o.ok){const m=await o.blob(),i=URL.createObjectURL(m),s=document.getElementById(n);s.src=i,s.addEventListener("click",()=>{const v=document.getElementById("enlargedQr");v.src=i;const p=document.getElementById("qrModal");p.style.display="flex"})}a++}}}
//# sourceMappingURL=Codes.entry.js.map
