const u=document.getElementById("FormId"),f=document.getElementById("PercentageQuestionGroup"),g=document.getElementById("NaamQuestionGroup");let i=0;addEventListener("DOMContentLoaded",async()=>{var n;const o=await fetch("/api/Rekrutings/DefaultQuestion");if(!o.ok)throw new Error(`Fout bij het ophalen van QuestionGroup ${o.status}`);const r=await o.json();for(const t of r){u.insertAdjacentHTML("beforebegin",`
            <label id="Question-${i}" data-question-id="${t.questionId}">${t.questionText}</label>
            <div id="${i}"></div>
        `);for(const s of t.optionIds)(n=document.getElementById(i.toString()))==null||n.insertAdjacentHTML("beforeend",`
                <div class="form-check">
                    <input type="checkbox" class="form-check-input" id="option-${i}" name="SelectedOptions" value="${s.optionIds}"/>
                    <label class="form-check-label" for="${s.optionIds}">${s.text}</label>
                </div>
            `);i++}});u.addEventListener("submit",async o=>{o.preventDefault();const r=[],n=[],t=new Set;document.querySelectorAll("[data-question-id]").forEach(e=>{var d;const p=e.getAttribute("data-question-id"),h=e.textContent||"",c=[];(d=e.nextElementSibling)==null||d.querySelectorAll("input[type=checkbox]:checked").forEach(m=>{const l=m,b=l.nextElementSibling,a=l.value;c.push(a),t.has(a)||(n.push({optionId:a,text:b.textContent||""}),t.add(a))}),r.push({questionId:p,questionText:h,optionIds:c})});const s={name:g.value,percentage:Number(f.value),questions:r,options:n};try{const e=await fetch("/api/Rekrutings/AddQuestionGroup",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(s)});if(!e.ok)throw new Error(`Fout bij het toevoegen van QuestionGroup: ${e.status}`);alert("QuestionGroup succesvol toegevoegd!"),u.reset()}catch(e){console.error("Error:",e),alert("Er is een fout opgetreden bij het toevoegen van de QuestionGroup.")}});
//# sourceMappingURL=RekruteringQuestionGroup.entry.js.map
