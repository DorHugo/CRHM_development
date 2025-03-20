const c=document.getElementById("ja"),i=document.getElementById("voornaam"),r=document.getElementById("achternaam"),m=document.getElementById("email"),l=document.getElementById("geboortedatum"),u=document.getElementById("formId"),f=document.getElementById("recruitmentId"),v=document.getElementById("ExtraQuestions");let e=0;u.addEventListener("submit",async n=>{n.preventDefault();const t={Meedoen:c.checked,Voornaam:i.value,Achternaam:r.value,Email:m.value,Geboortedatum:l.value};await fetch("/api/Accounts/AanmakenUser",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(t)})});addEventListener("DOMContentLoaded",async n=>{n.preventDefault();const t=await fetch(`/api/Accounts/GetExtraQuestions/${f.value}`,{method:"GET"});if(!t.ok)throw new Error(`HTTP error! status: ${t.status}`);const s=await t.json();for(const o of s){v.insertAdjacentHTML("beforeend",`
    <div class="card mb-3">
        <div class="card-body">
            <label class="form-label fw-bold" data-label-id="${o.id}" id="${e}">${o.text}</label>
            <div id="option-container-${e}" class="question-container mt-2"></div>
        </div>
    </div>
`);const a=document.getElementById(`option-container-${e}`);if(a)for(const d of o.options)a.insertAdjacentHTML("beforeend",`
            <div class="form-check mb-2">
                <input type="radio" class="form-check-input" id="option-${e}" name="SelectedOptions-${e}" value="${d.id}"/>
                <label class="form-check-label" for="option-${e}">${d.text}</label>
            </div>
        `);e++}});
//# sourceMappingURL=SignUpPanelLid.entry.js.map
