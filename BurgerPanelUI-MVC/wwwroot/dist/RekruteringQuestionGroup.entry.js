const r=document.getElementById("FormId"),b=document.getElementById("PercentageQuestionGroup"),f=document.getElementById("NaamQuestionGroup"),g=document.getElementById("QuestionGroups");let n=0;addEventListener("DOMContentLoaded",async()=>{var t;const s=await fetch("/api/Rekrutings/DefaultQuestion");if(!s.ok)throw new Error(`Fout bij het toevoegen van QuestionGroup ${s.status}`);const i=await s.json();for(const e of i){r.insertAdjacentHTML("beforebegin",`
            <label id="Question-${n}" data-question-id="${e.questionId}">${e.questionText}</label>
            <div id="${n}"></div>
        `);for(const o of e.optionIds)(t=document.getElementById(n.toString()))==null||t.insertAdjacentHTML("beforeend",`
                <div class="form-check">
                    <input type="checkbox" class="form-check-input" id="option-${n}" name="SelectedOptions" value="${o.optionIds}"/>
                    <label class="form-check-label" for="${o.optionIds}">${o.text}</label>
                </div>
            `);n++}});r==null||r.addEventListener("submit",async s=>{var o;s.preventDefault();const i=[];for(let a=0;a<n;a++){let c=document.getElementById(`Question-${a}`);const u=[],d=document.querySelectorAll(`input[name="SelectedOptions"]:checked[id="option-${a}"]`),l=Array.from(d,m=>m.value);u.push(...l);const p={QuestionId:(o=c.dataset.questionId)==null?void 0:o.toString(),OptionIds:u};i.push(p)}const t={Name:f.value,Percentage:Number(b.value),Questions:i},e=await fetch("/api/Rekrutings/AddQuestionGroup",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(t)});if(!e.ok)throw new Error(`Fout bij het toevoegen van QuestionGroup ${e.status}`);await e.json(),g.insertAdjacentHTML("beforebegin",`
     <div class="d-flex align-items-center border rounded p-2 gap-3 mt-3">
        <label data-QuestionGroup-Id="1" class="fw-bold flex-grow-1">${t.Name}</label>
        <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
        <input type="number" id="GroupsPercentage" value="${t.Percentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    </div>
    `)});
//# sourceMappingURL=RekruteringQuestionGroup.entry.js.map
