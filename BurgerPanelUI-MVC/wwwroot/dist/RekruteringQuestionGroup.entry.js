let b=document.getElementById("Gemeente"),h=document.getElementById("AantalDeelnemers"),p=document.getElementById("recruitmentId"),I=document.getElementById("GemeenteEnSize");I.addEventListener("click",async i=>{i.preventDefault();let e={recruitmentId:p.value,gemeente:b.value,sizeOfRecruitment:Number(h.value)};await fetch("/api/Organizations/UpdateGemeenteEnSizeOfRecruitment",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(e)})});let g=document.getElementById("FormId"),d=document.getElementById("PercentageQuestionGroup");d.addEventListener("change",async i=>{const e=document.getElementById("percentageError");(parseFloat(d.value)||0)>100?(e.classList.remove("d-none"),d.classList.add("is-invalid"),d.value="1OO"):(e.classList.add("d-none"),d.classList.remove("is-invalid"))});g.addEventListener("submit",async i=>{i.preventDefault();let e={defaultQuestions:[]},n=document.getElementById("NaamQuestionGroup");e.questionGroupName=n.value,e.questionGroupPercentage=Number(d.value),e.recruitmentId=p.value,document.querySelectorAll('input[type="radio"]:checked').forEach(r=>{var c;let s={questionId:r.id,optionIds:[{optionIds:r.value}]};(c=e.defaultQuestions)==null||c.push(s)});const t=await fetch("/api/Organizations/AddQuestionGroup",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(e)});if(!t.ok){const r=await t.text();throw new Error(`Fout bij het toevoegen van QuestionGroup: ${t.status} - ${r}`)}document.getElementById("QuestionGroups").insertAdjacentHTML("beforebegin",`
     <div class="d-flex align-items-center border rounded p-2 gap-3 mt-3">
        <label data-QuestionGroup-Id="1" class="fw-bold flex-grow-1">${e.questionGroupName}</label>
        <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
        <input type="number" id="GroupsPercentage" value="${e.questionGroupPercentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    </div>
    `),document.querySelectorAll('input[type="radio"]').forEach(r=>r.checked=!1),n.value="",d.value="",g.reset()});let x=document.getElementById("addOptionBtn"),l=[];x.addEventListener("click",async i=>{var t;i.preventDefault();let e=document.getElementById("optionInput");l.push({text:e.value});let n=document.getElementById("optionsContainer"),o=document.createElement("div");o.className="d-flex align-items-center mb-2",o.id=`${e.value}`,o.innerHTML=`
        <span class="flex-grow-1">${e.value}</span>
        <button type="button" class="btn btn-sm btn-outline-danger ms-2 remove-option" id="${e.value}">
            <i class="bi bi-x"></i>
        </button>
    `,n.appendChild(o),e.value="",(t=o.querySelector(".remove-option"))==null||t.addEventListener("click",function(){o.remove(),l=l.filter(a=>a.text!==o.id)}),console.log(l)});let Q=document.getElementById("addExtraQuestion");Q.addEventListener("click",async i=>{var y,E;i.preventDefault(),l.length<=1;let e=document.getElementById("questionInput"),n={recruitmentId:p.value,extraQuestions:[]},o={questionId:null,questionText:e.value,optionIds:l};(y=n.extraQuestions)==null||y.push(o);const t=await fetch("/api/Organizations/addExtraQuestion",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(n)});if(!t.ok){const u=await t.text();throw new Error(`Fout bij het toevoegen van QuestionGroup: ${t.status} - ${u}`)}const a=await t.json(),v=e.value,r=document.getElementById("ExtraQuestionsList"),s=document.createElement("div");s.className="card mb-3",s.id=`${a}`,s.innerHTML=`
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
`,r.appendChild(s);const c=document.getElementById(`options-${a}`);l.forEach((u,w)=>{const m=document.createElement("div");m.className="form-check mb-2",m.innerHTML=`
        <input class="form-check-input" type="radio" name="question-${a}">
        <label class="form-check-label" for="${a}">
            ${u.text}
        </label>
    `,c.appendChild(m)}),(E=s.querySelector(".delete-question"))==null||E.addEventListener("click",async function(){const u=await fetch(`/api/Organizations/DeleteExtraQuestion/${s.id}`,{method:"POST",headers:{"Content-Type":"application/json"}});u.ok||await u.text(),s.remove()});let f=document.getElementById("optionsContainer");l=[],e.value="",f.innerHTML=""});addEventListener("DOMContentLoaded",async i=>{i.preventDefault(),document.querySelectorAll(".delete-question").forEach(n=>{n.addEventListener("click",async o=>{o.preventDefault();const t=await fetch(`/api/Organizations/DeleteExtraQuestion/${n.id}`,{method:"POST",headers:{"Content-Type":"application/json"}});t.ok||await t.text(),document.getElementById(`${n.id}`).remove()})})});
//# sourceMappingURL=RekruteringQuestionGroup.entry.js.map
