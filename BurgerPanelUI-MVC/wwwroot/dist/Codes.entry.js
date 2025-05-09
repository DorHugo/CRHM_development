import{G as u}from"./assets/RestApi-D1JOAQCg.js";import{f as y}from"./assets/LotingModule-D0_5UWJ0.js";import{M as w}from"./assets/bootstrap.esm-B0YAJBZY.js";import"./assets/IdModules-CbmCjpdC.js";async function c(e,s,o){let i=await u(`/api/Organizations/GetNextOrPreviousTenCodes/${e.value}/${s}`);o.innerHTML="",i.forEach(l=>{o.insertAdjacentHTML("beforeend",`
            <div class="mb-2 p-2 bg-light rounded d-flex align-items-center">
                <span class="badge bg-primary me-2">Code</span>
                <span class="font-monospace">${l.code}</span>
                <span class="badge bg-primary me-2">Used</span>
                <span class="font-monospace">${l.used}</span>
            </div>
        `)})}async function b(e,s){(await u(`/api/Organizations/GetQuestionGroups/${e.value}`)).forEach(i=>{y({value:i.lotingId,text:i.name},s)})}async function p(e){e.innerHTML=`<div class="d-flex justify-content-center">
                      <div class="spinner-border text-primary" role="status">
                            <span class="visually-hidden">Loading...</span>
                        </div>
                    </div>`}async function E(e){let s=await u(`/api/Organizations/GetQuestionGroupInformation/${e}`),o=document.getElementById("modalContent");o.innerHTML=`
             <div class="card">
                 <div class="card-body">
                    <ul class="list-group list-group-flush">
                      ${s.map(l=>`
                      <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(l.defaultQuestions??[]).map(r=>r.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(l.defaultQuestions??[]).map(r=>(r.optionIds??[]).map(g=>g.text))}</span>
                      </li>
                     `).join("")}
                    </ul>
                </div>
             </div>
        `,new w(document.getElementById("questionGroupModal")).show()}let f=document.getElementById("InfoButton"),t=document.getElementById("ChosenQuestionGroup"),m=document.getElementById("ChosenPanel"),a=document.getElementById("CodesList"),v=document.getElementById("next"),d=document.getElementById("prev"),I=document.getElementById("DownloadButton"),n=0;m.addEventListener("change",async e=>{e.preventDefault(),await b(m,t),t.disabled=!1});t.addEventListener("change",async e=>{e.preventDefault(),n=0,await p(a),await c(t,n,a),f.disabled=!1,v.disabled=!1,d.disabled=!0});f.addEventListener("click",async e=>{e.preventDefault(),await E(t.value)});I.addEventListener("click",async e=>{e.preventDefault(),window.location.href=`/api/Organizations/DownloadCSVCodes/${t.value}`});v.addEventListener("click",async e=>{e.preventDefault(),n+=10,await p(a),await c(t,n,a),d.disabled=!1});d.addEventListener("click",async e=>{e.preventDefault(),n-=10,n-10<0&&(d.disabled=!0),await p(a),await c(t,n,a)});
//# sourceMappingURL=Codes.entry.js.map
