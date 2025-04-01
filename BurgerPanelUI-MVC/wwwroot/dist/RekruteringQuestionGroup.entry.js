const p=document.getElementById("FormId"),v=document.getElementById("PercentageQuestionGroup"),l=document.getElementById("NaamQuestionGroup"),x=document.getElementById("QuestionGroups");let t=0;document.addEventListener("DOMContentLoaded",async()=>{try{const e=await fetch("/api/Organization/DefaultQuestion");if(!e.ok)throw new Error(`Fout bij het ophalen van QuestionGroup ${e.status}`);const a=await e.json();for(const o of a){p.insertAdjacentHTML("beforebegin",`
                <label id="Question-${t}" data-question-id="${o.questionId}">${o.questionText}</label>
                <div id="question-container-${t}" class="question-container"></div>
            `);const s=document.getElementById(`question-container-${t}`);if(s)for(const i of o.optionIds)s.insertAdjacentHTML("beforeend",`
                        <div class="form-check">
                            <input type="radio" class="form-check-input" id="option-${t}" name="SelectedOptions-${t}" value="${i.optionIds}"/>
                            <label class="form-check-label" for="option-${t}">${i.text}</label>
                        </div>
                    `);t++}}catch(e){console.error("Error loading questions:",e)}});p.addEventListener("submit",async e=>{e.preventDefault();const a=l.value;if(!a){alert("Vul een naam in voor de QuestionGroup!");return}console.log("Name Input Value:",l.value);const o=[],s=[],i=new Set;document.querySelectorAll("[data-question-id]").forEach(n=>{var f;const I=crypto.randomUUID(),y=((f=n.textContent)==null?void 0:f.trim())||"",m=[],d=n.nextElementSibling;d&&d.classList.contains("question-container")&&d.querySelectorAll("input[type=radio]:checked").forEach(q=>{var h;const b=q,u=b.value,g=((h=b.nextElementSibling)==null?void 0:h.textContent)||"";m.push({text:g,optionIds:u}),i.has(u)||(s.push({optionId:u,OptionText:g}),i.add(u))}),o.push({questionId:I,questionText:y,optionIds:m})});const c={Name:a,percentage:Number(v.value),questions:o,options:s},r=await fetch(`/api/Organization/AddQuestionGroup/${recruitmentId.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(c)});if(!r.ok){const n=await r.text();throw new Error(`Fout bij het toevoegen van QuestionGroup: ${r.status} - ${n}`)}await r.json(),x.insertAdjacentHTML("beforebegin",`
     <div class="d-flex align-items-center border rounded p-2 gap-3 mt-3">
        <label data-QuestionGroup-Id="1" class="fw-bold flex-grow-1">${c.Name}</label>
        <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
        <input type="number" id="GroupsPercentage" value="${c.percentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    </div>
    `),document.querySelectorAll('input[type="radio"]').forEach(n=>n.checked=!1),l.value="",v.value="",p.reset()});
//# sourceMappingURL=RekruteringQuestionGroup.entry.js.map
