import{M as h}from"./assets/bootstrap.esm-DXdCWnwj.js";let x=document.getElementById("Gemeente"),w=document.getElementById("AantalDeelnemers"),E=document.getElementById("recruitmentId"),G=document.getElementById("GemeenteEnSize");G.addEventListener("click",async a=>{a.preventDefault();let e={recruitmentId:E.value,gemeente:x.value,sizeOfRecruitment:Number(w.value)};await fetch("/api/Organizations/UpdateGemeenteEnSizeOfRecruitment",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(e)})});let b=document.getElementById("FormId"),v=document.getElementById("PercentageQuestionGroup");v.addEventListener("change",async a=>{const e=document.getElementById("percentageError"),i=parseFloat(v.value)||0;i>100||i<0?(e.classList.remove("d-none"),v.classList.add("is-invalid")):(e.classList.add("d-none"),v.classList.remove("is-invalid"))});b.addEventListener("submit",async a=>{a.preventDefault();let e={defaultQuestions:[]},i=document.getElementById("NaamQuestionGroup");e.questionGroupName=i.value,e.questionGroupPercentage=Number(v.value),e.recruitmentId=E.value,document.querySelectorAll('input[type="radio"]:checked').forEach(s=>{var d;let r={questionId:s.id,optionIds:[{optionIds:s.value}]};(d=e.defaultQuestions)==null||d.push(r)});const n=await fetch("/api/Organizations/AddQuestionGroup",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(e)});if(!n.ok){const s=await n.text();throw new Error(`Fout bij het toevoegen van QuestionGroup: ${n.status} - ${s}`)}let o=await n.json();document.getElementById("QuestionGroups").insertAdjacentHTML("beforebegin",`
     <div class="d-flex align-items-center border rounded p-2 gap-3 mt-3">
        <a id="${o}" 
           class="fw-bold flex-grow-1 text-decoration-none text-dark question-group-link">${e.questionGroupName}</a>
        <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
        <input type="number" id="GroupsPercentage" value="${e.questionGroupPercentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    </div>
    `);let p=document.getElementById(`${o}`);p.addEventListener("click",async s=>{const d=await(await fetch(`/api/Organizations/GetQuestionGroupInformation/${p.id}`,{method:"GET"})).json();let y=document.getElementById("modalContent");y.innerHTML=`
             <div class="card">
                 <div class="card-body">
                    <ul class="list-group list-group-flush">
                      ${d.map(f=>`
                      <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(f.defaultQuestions??[]).map(m=>m.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(f.defaultQuestions??[]).map(m=>(m.optionIds??[]).map(I=>I.text))}</span>
                      </li>
                     `).join("")}
                    </ul>
                </div>
             </div>
        `,new h(document.getElementById("questionGroupModal")).show()}),document.querySelectorAll('input[type="radio"]').forEach(s=>s.checked=!1),i.value="",v.value="",b.reset()});let Q=document.getElementById("addOptionBtn"),u=[];Q.addEventListener("click",async a=>{var n;a.preventDefault();let e=document.getElementById("optionInput");u.push({text:e.value});let i=document.getElementById("optionsContainer"),t=document.createElement("div");t.className="d-flex align-items-center mb-2",t.id=`${e.value}`,t.innerHTML=`
        <span class="flex-grow-1">${e.value}</span>
        <button type="button" class="btn btn-sm btn-outline-danger ms-2 remove-option" id="${e.value}">
            <i class="bi bi-x"></i>
        </button>
    `,i.appendChild(t),e.value="",(n=t.querySelector(".remove-option"))==null||n.addEventListener("click",function(){t.remove(),u=u.filter(o=>o.text!==t.id)}),console.log(u)});let $=document.getElementById("addExtraQuestion");$.addEventListener("click",async a=>{var d,y;a.preventDefault(),u.length<=1;let e=document.getElementById("questionInput"),i={recruitmentId:E.value,extraQuestions:[]},t={questionId:null,questionText:e.value,optionIds:u};(d=i.extraQuestions)==null||d.push(t);const n=await fetch("/api/Organizations/addExtraQuestion",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(i)});if(!n.ok){const c=await n.text();throw new Error(`Fout bij het toevoegen van QuestionGroup: ${n.status} - ${c}`)}const o=await n.json(),g=e.value,p=document.getElementById("ExtraQuestionsList"),l=document.createElement("div");l.className="card mb-3",l.id=`${o}`,l.innerHTML=`
    <div class="card-body">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <h5 class="card-title mb-0">${g}</h5>
            <button class="btn btn-sm btn-outline-danger delete-question" id="${o}">
                <i class="bi bi-trash"></i> Delete
            </button>
        </div>
        <div class="options-container" id="options-${o}">
        </div>
    </div>
`,p.appendChild(l);const s=document.getElementById(`options-${o}`);u.forEach((c,f)=>{const m=document.createElement("div");m.className="form-check mb-2",m.innerHTML=`
        <input class="form-check-input" type="radio" name="question-${o}">
        <label class="form-check-label" for="${o}">
            ${c.text}
        </label>
    `,s.appendChild(m)}),(y=l.querySelector(".delete-question"))==null||y.addEventListener("click",async function(){const c=await fetch(`/api/Organizations/DeleteExtraQuestion/${l.id}`,{method:"POST",headers:{"Content-Type":"application/json"}});c.ok||await c.text(),l.remove()});let r=document.getElementById("optionsContainer");u=[],e.value="",r.innerHTML=""});addEventListener("DOMContentLoaded",async a=>{a.preventDefault(),document.querySelectorAll(".delete-question").forEach(t=>{t.addEventListener("click",async n=>{n.preventDefault();const o=await fetch(`/api/Organizations/DeleteExtraQuestion/${t.id}`,{method:"POST",headers:{"Content-Type":"application/json"}});o.ok||await o.text(),document.getElementById(`${t.id}`).remove()})}),document.querySelectorAll(".question-group-link").forEach(t=>{t.addEventListener("click",async n=>{const g=await(await fetch(`/api/Organizations/GetQuestionGroupInformation/${t.id}`,{method:"GET"})).json();let p=document.getElementById("modalContent");p.innerHTML=`
    <div class="card">
        <div class="card-body">
            <ul class="list-group list-group-flush">
                ${g.map(s=>`
                    <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(s.defaultQuestions??[]).map(r=>r.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(s.defaultQuestions??[]).map(r=>(r.optionIds??[]).map(d=>d.text))}</span>
                    </li>
                `).join("")}
            </ul>
        </div>
    </div>
`,new h(document.getElementById("questionGroupModal")).show()})})});
//# sourceMappingURL=RekruteringQuestionGroup.entry.js.map
