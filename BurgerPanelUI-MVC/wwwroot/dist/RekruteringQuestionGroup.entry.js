const c=document.getElementById("FormId"),g=document.getElementById("PercentageQuestionGroup"),v=document.getElementById("NaamQuestionGroup");let s=0;addEventListener("DOMContentLoaded",async()=>{var o;const t=await fetch("/api/Rekrutings/DefaultQuestion");if(!t.ok)throw new Error(`Fout bij het ophalen van QuestionGroup ${t.status}`);const i=await t.json();for(const e of i){c.insertAdjacentHTML("beforebegin",`
            <label id="Question-${s}" data-question-id="${e.questionId}">${e.questionText}</label>
            <div id="${s}"></div>
        `);for(const n of e.optionIds)(o=document.getElementById(s.toString()))==null||o.insertAdjacentHTML("beforeend",`
                <div class="form-check">
                    <input type="checkbox" class="form-check-input" id="option-${s}" name="SelectedOptions" value="${n.optionIds}"/>
                    <label class="form-check-label" for="${n.optionIds}">${n.text}</label>
                </div>
            `);s++}});c.addEventListener("submit",async t=>{t.preventDefault();const i=[],o=[],e=new Set;document.querySelectorAll("[data-question-id]").forEach(u=>{var l;const m=u.getAttribute("data-question-id"),h=u.textContent||"",r=[];(l=u.nextElementSibling)==null||l.querySelectorAll("input[type=checkbox]:checked").forEach(b=>{const p=b,f=p.nextElementSibling,a=p.value;r.push(a),e.has(a)||(o.push({optionId:a,text:f.textContent||""}),e.add(a))}),i.push({questionId:m,questionText:h,optionIds:r})});const n={name:v.value,percentage:Number(g.value),questions:i,options:o},d=await fetch("/api/Rekrutings/AddQuestionGroup",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(n)});if(!d.ok)throw new Error(`Fout bij het toevoegen van QuestionGroup: ${d.status}`);alert("QuestionGroup succesvol toegevoegd!"),c.reset()});
//# sourceMappingURL=RekruteringQuestionGroup.entry.js.map
