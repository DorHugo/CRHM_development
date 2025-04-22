let d=document.getElementById("ChosenQuestionGroup"),a=document.getElementById("ChosenPanel"),s=document.getElementById("CodesList"),r=document.getElementById("SubmitButton"),c=[],p="";async function u(e){return await(await fetch(`/api/Organizations/GetNextTenCodes/${p}`,{method:"GET",headers:{"Content-Type":"application/json"},body:JSON.stringify({currentPosition:e})})).json()}a.addEventListener("change",async e=>{e.preventDefault();const t=a.options[a.selectedIndex].id;(await(await fetch(`/api/Organizations/GetQuestionGroups/${t}`,{method:"Get"})).json()).forEach(l=>{d.insertAdjacentHTML("beforeend",`
        <option id="${l.lotingId}">${l.name}</option>
     `)}),d.disabled=!1,r.disabled=!1});let i=1,n=10;r.addEventListener("click",async e=>{e.preventDefault(),s.innerHTML=`
                   <div class="d-flex justify-content-center">
                      <div class="spinner-border text-primary" role="status">
                            <span class="visually-hidden">Loading...</span>
                        </div>
                    </div>
                `,p=d.options[d.selectedIndex].id,c=await u(0),i=1,n=9,s.innerHTML="",c.forEach(t=>{s.insertAdjacentHTML("beforeend",`
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${t}</span>
            </div>
        `)}),m.disabled=!1});let m=document.getElementById("next"),f=document.getElementById("prev");m.addEventListener("click",async e=>{e.preventDefault(),n++;let o=await u(n);s.innerHTML="",i++,n=9+n,o.forEach(t=>{s.insertAdjacentHTML("beforeend",`
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${t}</span>
            </div>
        `)}),i==2&&(f.disabled=!1)});f.addEventListener("click",async e=>{e.preventDefault()});
//# sourceMappingURL=Codes.entry.js.map
