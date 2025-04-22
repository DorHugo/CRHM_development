let o=document.getElementById("ChosenQuestionGroup"),c=document.getElementById("ChosenPanel"),s=document.getElementById("CodesList"),m=document.getElementById("SubmitButton"),l=[];c.addEventListener("change",async n=>{n.preventDefault();const t=c.options[c.selectedIndex].id;(await(await fetch(`/api/Organizations/GetQuestionGroups/${t}`,{method:"Get"})).json()).forEach(a=>{o.insertAdjacentHTML("beforeend",`
        <option id="${a.lotingId}">${a.name}</option>
     `)}),o.disabled=!1,m.disabled=!1});let i=1,e=15;m.addEventListener("click",async n=>{n.preventDefault(),s.innerHTML=`
                   <div class="d-flex justify-content-center">
                      <div class="spinner-border text-primary" role="status">
                            <span class="visually-hidden">Loading...</span>
                        </div>
                    </div>
                `;const t=o.options[o.selectedIndex].id;l=await(await fetch(`/api/Organizations/GetCodes/${t}`,{method:"Get"})).json();let p=l.slice(0,10);i=1,e=9,s.innerHTML="",p.forEach(a=>{s.insertAdjacentHTML("beforeend",`
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${a.code}</span>
            </div>
        `)}),u.disabled=!1});let u=document.getElementById("next"),r=document.getElementById("prev");u.addEventListener("click",async n=>{n.preventDefault(),e++;let d=l.slice(e,e+9);s.innerHTML="",i++,e=9+e,d.forEach(t=>{s.insertAdjacentHTML("beforeend",`
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${t.code}</span>
            </div>
        `)}),i==2&&(r.disabled=!1)});r.addEventListener("click",async n=>{n.preventDefault(),e--;let d=l.slice(e-19,e);s.innerHTML="",i--,e=e-19,d.forEach(t=>{s.insertAdjacentHTML("beforeend",`
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${t.code}</span>
            </div>
        `)}),i==1&&(r.disabled=!0)});
//# sourceMappingURL=Codes.entry.js.map
