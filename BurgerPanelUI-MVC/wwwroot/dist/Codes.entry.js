import{M as h}from"./assets/bootstrap.esm-B0YAJBZY.js";const m=document.getElementById("ToonQuestionGroup");let d=document.getElementById("ChosenQuestionGroup"),c=document.getElementById("ChosenPanel"),o=document.getElementById("CodesList"),f=document.getElementById("SubmitButton"),E=document.getElementById("DownloadButton"),u=[],g="";async function p(e){return await(await fetch(`/api/Organizations/GetNextTenCodes/${g}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(e)})).json()}c.addEventListener("change",async e=>{e.preventDefault();const t=c.options[c.selectedIndex].id;(await(await fetch(`/api/Organizations/GetQuestionGroups/${t}`,{method:"Get"})).json()).forEach(a=>{d.insertAdjacentHTML("beforeend",`
        <option value="${a.lotingId}">${a.name}</option>
     `)}),d.disabled=!1,f.disabled=!1,m.disabled=!1});let i=1,n=10;f.addEventListener("click",async e=>{e.preventDefault(),o.innerHTML=`
                   <div class="d-flex justify-content-center">
                      <div class="spinner-border text-primary" role="status">
                            <span class="visually-hidden">Loading...</span>
                        </div>
                    </div>
                `,g=d.options[d.selectedIndex].value,u=await p(0),i=1,n=9,o.innerHTML="",u.forEach(t=>{o.insertAdjacentHTML("beforeend",`
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${t}</span>
            </div>
        `)}),v.disabled=!1});let v=document.getElementById("next"),r=document.getElementById("prev");v.addEventListener("click",async e=>{e.preventDefault(),n++;let s=await p(n);o.innerHTML="",i++,n=9+n,s.forEach(t=>{o.insertAdjacentHTML("beforeend",`
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${t}</span>
            </div>
        `)}),i==2&&(r.disabled=!1)});r.addEventListener("click",async e=>{e.preventDefault(),n--;let s=await p(-n);o.innerHTML="",i--,n=n-9,s.forEach(t=>{o.insertAdjacentHTML("beforeend",`
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${t}</span>
            </div>
        `)}),i==1&&(r.disabled=!0)});E.addEventListener("click",async e=>{e.preventDefault(),window.location.href=`/api/Organizations/DownloadCSVCodes/${d.value}`});m.addEventListener("click",async()=>{const s=await(await fetch(`/api/Organizations/GetQuestionGroupInformation/${d.value}`,{method:"GET"})).json();let t=document.getElementById("modalContent");t.innerHTML=`
             <div class="card">
                 <div class="card-body">
                    <ul class="list-group list-group-flush">
                      ${s.map(l=>`
                      <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(l.defaultQuestions??[]).map(a=>a.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(l.defaultQuestions??[]).map(a=>(a.optionIds??[]).map(y=>y.text))}</span>
                      </li>
                     `).join("")}
                    </ul>
                </div>
             </div>
        `,new h(document.getElementById("questionGroupModal")).show()});
//# sourceMappingURL=Codes.entry.js.map
