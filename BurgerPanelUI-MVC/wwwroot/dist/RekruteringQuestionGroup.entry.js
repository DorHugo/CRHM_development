const c=document.getElementById("FormId"),d=document.getElementById("PercentageQuestionGroup"),l=document.getElementById("NaamQuestionGroup"),h=document.getElementById("QuestionGroups");let n=0;addEventListener("DOMContentLoaded",async()=>{var t;const s=await fetch("/api/Rekrutings/DefaultQuestion");if(!s.ok)throw new Error(`Fout bij het toevoegen van QuestionGroup ${s.status}`);const i=await s.json();for(const e of i){c.insertAdjacentHTML("beforebegin",`
            <label id="Question-${n}" data-question-id="${e.questionId}">${e.questionText}</label>
            <div id="${n}"></div>
        `);for(const a of e.optionIds)(t=document.getElementById(n.toString()))==null||t.insertAdjacentHTML("beforeend",`
                <div class="form-check">
                    <input type="checkbox" class="form-check-input" id="option-${n}" name="SelectedOptions" value="${a.optionIds}"/>
                    <label class="form-check-label" for="${a.optionIds}">${a.text}</label>
                </div>
            `);n++}});c==null||c.addEventListener("submit",async s=>{var r;s.preventDefault();const i=[];for(let o=0;o<n;o++){let p=document.getElementById(`Question-${o}`);const u=[],m=document.querySelectorAll(`input[name="SelectedOptions"]:checked[id="option-${o}"]`),b=Array.from(m,g=>g.value);u.push(...b);const f={QuestionId:(r=p.dataset.questionId)==null?void 0:r.toString(),OptionIds:u};i.push(f)}const t={Name:l.value,Percentage:Number(d.value),Questions:i},e=await fetch("/api/Rekrutings/AddQuestionGroup",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(t)});if(!e.ok)throw new Error(`Fout bij het toevoegen van QuestionGroup ${e.status}`);await e.json(),h.insertAdjacentHTML("beforebegin",`
     <div class="d-flex align-items-center border rounded p-2 gap-3 mt-3">
        <label data-QuestionGroup-Id="1" class="fw-bold flex-grow-1">${t.Name}</label>
        <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
        <input type="number" id="GroupsPercentage" value="${t.Percentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    </div>
    `),document.querySelectorAll('input[type="checkbox"]').forEach(o=>o.checked=!1),l.value="",d.value=""});
//# sourceMappingURL=RekruteringQuestionGroup.entry.js.map
