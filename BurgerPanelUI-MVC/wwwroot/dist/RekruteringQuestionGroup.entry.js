const p=document.getElementById("FormId"),v=document.getElementById("PercentageQuestionGroup"),d=document.getElementById("NaamQuestionGroup"),q=document.getElementById("QuestionGroups");let n=0;document.addEventListener("DOMContentLoaded",async()=>{try{const e=await fetch("/api/Rekrutings/DefaultQuestion");if(!e.ok)throw new Error(`Fout bij het ophalen van QuestionGroup ${e.status}`);const a=await e.json();for(const t of a){p.insertAdjacentHTML("beforebegin",`
                <label id="Question-${n}" data-question-id="${t.questionId}">${t.questionText}</label>
                <div id="question-container-${n}" class="question-container"></div>
            `);const s=document.getElementById(`question-container-${n}`);if(s)for(const i of t.optionIds)s.insertAdjacentHTML("beforeend",`
                        <div class="form-check">
                            <input type="checkbox" class="form-check-input" id="option-${n}" name="SelectedOptions" value="${i.optionIds}"/>
                            <label class="form-check-label" for="option-${n}">${i.text}</label>
                        </div>
                    `);n++}}catch(e){console.error("Error loading questions:",e)}});p.addEventListener("submit",async e=>{e.preventDefault();const a=d.value;if(!a){alert("Vul een naam in voor de QuestionGroup!");return}console.log("Name Input Value:",d.value);const t=[],s=[],i=new Set;document.querySelectorAll("[data-question-id]").forEach(o=>{var f;const x=crypto.randomUUID(),I=((f=o.textContent)==null?void 0:f.trim())||"",m=[],l=o.nextElementSibling;l&&l.classList.contains("question-container")&&l.querySelectorAll("input[type=checkbox]:checked").forEach(y=>{var g;const b=y,c=b.value,h=((g=b.nextElementSibling)==null?void 0:g.textContent)||"";m.push({text:h,optionIds:c}),i.has(c)||(s.push({optionId:c,OptionText:h}),i.add(c))}),t.push({questionId:x,questionText:I,optionIds:m})});const u={Name:a,percentage:Number(v.value),questions:t,options:s},r=await fetch(`/api/Rekrutings/AddQuestionGroup/${recruitmentId.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(u)});if(!r.ok){const o=await r.text();throw new Error(`Fout bij het toevoegen van QuestionGroup: ${r.status} - ${o}`)}await r.json(),$,q.insertAdjacentHTML("beforebegin",`
     <div class="d-flex align-items-center border rounded p-2 gap-3 mt-3">
        <label data-QuestionGroup-Id="1" class="fw-bold flex-grow-1">${u.Name}</label>
        <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
        <input type="number" id="GroupsPercentage" value="${u.percentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    </div>
    `),document.querySelectorAll('input[type="checkbox"]').forEach(o=>o.checked=!1),d.value="",v.value="",p.reset()});
//# sourceMappingURL=RekruteringQuestionGroup.entry.js.map
