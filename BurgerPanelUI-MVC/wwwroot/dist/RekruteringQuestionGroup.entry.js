let b=document.getElementById("Gemeente"),h=document.getElementById("AantalDeelnemers"),p=document.getElementById("recruitmentId"),I=document.getElementById("GemeenteEnSize");I.addEventListener("click",async i=>{i.preventDefault();let e={recruitmentId:p.value,gemeente:b.value,sizeOfRecruitment:Number(h.value)};await fetch("/api/Organizations/UpdateGemeenteEnSizeOfRecruitment",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(e)})});let g=document.getElementById("FormId"),u=document.getElementById("PercentageQuestionGroup");u.addEventListener("change",async i=>{const e=document.getElementById("percentageError"),t=parseFloat(u.value)||0;t>100||t<0?(e.classList.remove("d-none"),u.classList.add("is-invalid")):(e.classList.add("d-none"),u.classList.remove("is-invalid"))});g.addEventListener("submit",async i=>{i.preventDefault();let e={defaultQuestions:[]},t=document.getElementById("NaamQuestionGroup");e.questionGroupName=t.value,e.questionGroupPercentage=Number(u.value),e.recruitmentId=p.value,document.querySelectorAll('input[type="radio"]:checked').forEach(r=>{var c;let s={questionId:r.id,optionIds:[{optionIds:r.value}]};(c=e.defaultQuestions)==null||c.push(s)});const n=await fetch("/api/Organizations/AddQuestionGroup",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(e)});if(!n.ok){const r=await n.text();throw new Error(`Fout bij het toevoegen van QuestionGroup: ${n.status} - ${r}`)}document.getElementById("QuestionGroups").insertAdjacentHTML("beforebegin",`
     <div class="d-flex align-items-center border rounded p-2 gap-3 mt-3">
        <label data-QuestionGroup-Id="1" class="fw-bold flex-grow-1">${e.questionGroupName}</label>
        <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
        <input type="number" id="GroupsPercentage" value="${e.questionGroupPercentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    </div>
    `),document.querySelectorAll('input[type="radio"]').forEach(r=>r.checked=!1),t.value="",u.value="",g.reset()});let x=document.getElementById("addOptionBtn"),l=[];x.addEventListener("click",async i=>{var n;i.preventDefault();let e=document.getElementById("optionInput");l.push({text:e.value});let t=document.getElementById("optionsContainer"),o=document.createElement("div");o.className="d-flex align-items-center mb-2",o.id=`${e.value}`,o.innerHTML=`
        <span class="flex-grow-1">${e.value}</span>
        <button type="button" class="btn btn-sm btn-outline-danger ms-2 remove-option" id="${e.value}">
            <i class="bi bi-x"></i>
        </button>
    `,t.appendChild(o),e.value="",(n=o.querySelector(".remove-option"))==null||n.addEventListener("click",function(){o.remove(),l=l.filter(a=>a.text!==o.id)}),console.log(l)});let Q=document.getElementById("addExtraQuestion");Q.addEventListener("click",async i=>{var y,E;i.preventDefault(),l.length<=1;let e=document.getElementById("questionInput"),t={recruitmentId:p.value,extraQuestions:[]},o={questionId:null,questionText:e.value,optionIds:l};(y=t.extraQuestions)==null||y.push(o);const n=await fetch("/api/Organizations/addExtraQuestion",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(t)});if(!n.ok){const d=await n.text();throw new Error(`Fout bij het toevoegen van QuestionGroup: ${n.status} - ${d}`)}const a=await n.json(),v=e.value,r=document.getElementById("ExtraQuestionsList"),s=document.createElement("div");s.className="card mb-3",s.id=`${a}`,s.innerHTML=`
    <div class="card-body">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <h5 class="card-title mb-0">${v}</h5>
            <button class="btn btn-sm btn-outline-danger delete-question" id="${a}">
                <i class="bi bi-trash"></i> Delete
            </button>
        </div>
        <div class="options-container" id="options-${a}">
        </div>
    </div>
`,r.appendChild(s);const c=document.getElementById(`options-${a}`);l.forEach((d,w)=>{const m=document.createElement("div");m.className="form-check mb-2",m.innerHTML=`
        <input class="form-check-input" type="radio" name="question-${a}">
        <label class="form-check-label" for="${a}">
            ${d.text}
        </label>
    `,c.appendChild(m)}),(E=s.querySelector(".delete-question"))==null||E.addEventListener("click",async function(){const d=await fetch(`/api/Organizations/DeleteExtraQuestion/${s.id}`,{method:"POST",headers:{"Content-Type":"application/json"}});d.ok||await d.text(),s.remove()});let f=document.getElementById("optionsContainer");l=[],e.value="",f.innerHTML=""});addEventListener("DOMContentLoaded",async i=>{i.preventDefault(),document.querySelectorAll(".delete-question").forEach(t=>{t.addEventListener("click",async o=>{o.preventDefault();const n=await fetch(`/api/Organizations/DeleteExtraQuestion/${t.id}`,{method:"POST",headers:{"Content-Type":"application/json"}});n.ok||await n.text(),document.getElementById(`${t.id}`).remove()})})});
//# sourceMappingURL=RekruteringQuestionGroup.entry.js.map
