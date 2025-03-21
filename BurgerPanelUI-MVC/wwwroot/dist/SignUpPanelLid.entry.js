const i=document.getElementById("ja"),l=document.getElementById("voornaam"),m=document.getElementById("achternaam"),u=document.getElementById("email"),f=document.getElementById("geboortedatum"),v=document.getElementById("formId"),p=document.getElementById("codeId"),y=document.getElementById("recruitmentId"),E=document.getElementById("ExtraQuestions"),r=[];let e=0;v.addEventListener("submit",async d=>{if(d.preventDefault(),i.checked)for(let t=0;t<e;t++){const n=document.querySelectorAll(`input[type="radio"][name="SelectedOptions-${t}"]`),a=document.getElementById(`${t}`).dataset.id;n.forEach(c=>{c.checked&&(r.push({OptionId:c.value,QuestionId:a}),console.log(c.value),console.log(a))})}const o={Meedoen:i.checked,Voornaam:l.value,Achternaam:m.value,Email:u.value,Geboortedatum:f.value,Code:p.value,ExtraQuestionsAntwoorden:r};await fetch("/api/Accounts/AanmakenUser",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(o)})});addEventListener("DOMContentLoaded",async d=>{d.preventDefault();const o=await fetch(`/api/Accounts/GetExtraQuestions/${y.value}`,{method:"GET"});if(!o.ok)throw new Error(`HTTP error! status: ${o.status}`);const t=await o.json();for(const n of t){E.insertAdjacentHTML("beforeend",`
    <div class="card mb-3">
        <div class="card-body">
            <label class="form-label fw-bold" data-id="${n.id}" id="${e}">${n.text}</label>
            <div id="option-container-${e}" class="question-container mt-2"></div>
        </div>
    </div>
`);const s=document.getElementById(`option-container-${e}`);if(s)for(const a of n.options)s.insertAdjacentHTML("beforeend",`
            <div class="form-check mb-2">
                <input type="radio" class="form-check-input" id="option-${e}" name="SelectedOptions-${e}" value="${a.id}"/>
                <label class="form-check-label" for="option-${e}">${a.text}</label>
            </div>
        `);e++}});
//# sourceMappingURL=SignUpPanelLid.entry.js.map
