let o=document.getElementById("ChosenQuestionGroup"),i=document.getElementById("ChosenPanel"),s=document.getElementById("CodesList"),u=document.getElementById("SubmitButton"),g=document.getElementById("DownloadButton"),p=[],m="";async function c(e){return await(await fetch(`/api/Organizations/GetNextTenCodes/${m}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(e)})).json()}i.addEventListener("change",async e=>{e.preventDefault();const t=i.options[i.selectedIndex].id;(await(await fetch(`/api/Organizations/GetQuestionGroups/${t}`,{method:"Get"})).json()).forEach(r=>{o.insertAdjacentHTML("beforeend",`
        <option value="${r.lotingId}">${r.name}</option>
     `)}),o.disabled=!1,u.disabled=!1});let d=1,n=10;u.addEventListener("click",async e=>{e.preventDefault(),s.innerHTML=`
                   <div class="d-flex justify-content-center">
                      <div class="spinner-border text-primary" role="status">
                            <span class="visually-hidden">Loading...</span>
                        </div>
                    </div>
                `,m=o.options[o.selectedIndex].value,p=await c(0),d=1,n=9,s.innerHTML="",p.forEach(t=>{s.insertAdjacentHTML("beforeend",`
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${t}</span>
            </div>
        `)}),f.disabled=!1});let f=document.getElementById("next"),l=document.getElementById("prev");f.addEventListener("click",async e=>{e.preventDefault(),n++;let a=await c(n);s.innerHTML="",d++,n=9+n,a.forEach(t=>{s.insertAdjacentHTML("beforeend",`
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${t}</span>
            </div>
        `)}),d==2&&(l.disabled=!1)});l.addEventListener("click",async e=>{e.preventDefault(),n--;let a=await c(-n);s.innerHTML="",d--,n=n-9,a.forEach(t=>{s.insertAdjacentHTML("beforeend",`
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${t}</span>
            </div>
        `)}),d==1&&(l.disabled=!0)});g.addEventListener("click",async e=>{e.preventDefault(),window.location.href=`/api/Organizations/DownloadCSVCodes/${o.value}`});
//# sourceMappingURL=Codes.entry.js.map
