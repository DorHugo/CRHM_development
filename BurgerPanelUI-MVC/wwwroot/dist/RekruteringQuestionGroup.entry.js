const f=document.getElementById("FormId"),y=document.getElementById("PercentageQuestionGroup"),m=document.getElementById("NaamQuestionGroup"),x=document.getElementById("QuestionGroups");let t=0;document.addEventListener("DOMContentLoaded",async()=>{try{const e=await fetch("/api/Organizations/DefaultQuestion");if(!e.ok)throw new Error(`Fout bij het ophalen van QuestionGroup ${e.status}`);const a=await e.json();console.log("Geresponseerde data van backend:",a);for(const n of a){f.insertAdjacentHTML("beforebegin",`
                <label id="Question-${t}" data-question-id="${n.questionId}">${n.questionText}</label>
                <div id="question-container-${t}" class="question-container"></div>
            `);const i=document.getElementById(`question-container-${t}`);if(i)for(const r of n.optionIds)i.insertAdjacentHTML("beforeend",`
                        <div class="form-check">
                            <input type="radio" class="form-check-input" id="option-${t}" name="SelectedOptions-${t}" value="${r.optionIds}"/>
                            <label class="form-check-label" for="option-${t}">${r.text}</label>
                        </div>
                    `);t++}}catch(e){console.error("Error loading questions:",e)}});f.addEventListener("submit",async e=>{e.preventDefault();const a=m.value;if(!a){alert("Vul een naam in voor de QuestionGroup!");return}console.log("Name Input Value:",m.value);const n=[],i=[],r=new Set;document.querySelectorAll("[data-question-id]").forEach(o=>{var b;function $(){const d=new Uint8Array(16);return crypto.getRandomValues(d),[...d].map((c,s)=>[4,6,8,10].includes(s)?(c&63|128).toString(16).padStart(2,"0"):c.toString(16).padStart(2,"0")).join("").replace(/^(.{8})(.{4})(.{4})(.{4})(.{12})$/,"$1-$2-$3-$4-$5")}const I=$(),q=((b=o.textContent)==null?void 0:b.trim())||"",g=[],p=o.nextElementSibling;p&&p.classList.contains("question-container")&&p.querySelectorAll("input[type=radio]:checked").forEach(d=>{var v;const c=d,s=c.value,h=((v=c.nextElementSibling)==null?void 0:v.textContent)||"";g.push({text:h,optionIds:s}),r.has(s)||(i.push({optionId:s,OptionText:h}),r.add(s))}),n.push({questionId:I,questionText:q,optionIds:g})});const l={Name:a,percentage:Number(y.value),questions:n,options:i},u=await fetch(`/api/Organizations/AddQuestionGroup/${recruitmentId.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(l)});if(!u.ok){const o=await u.text();throw new Error(`Fout bij het toevoegen van QuestionGroup: ${u.status} - ${o}`)}await u.json(),x.insertAdjacentHTML("beforebegin",`
     <div class="d-flex align-items-center border rounded p-2 gap-3 mt-3">
        <label data-QuestionGroup-Id="1" class="fw-bold flex-grow-1">${l.Name}</label>
        <label for="GroupsPercentage" class="mb-0 small">Percentage:</label>
        <input type="number" id="GroupsPercentage" value="${l.percentage}" class="form-control form-control-sm text-center" style="width: 70px;">
    </div>
    `),document.querySelectorAll('input[type="radio"]').forEach(o=>o.checked=!1),m.value="",y.value="",f.reset()});
//# sourceMappingURL=RekruteringQuestionGroup.entry.js.map
