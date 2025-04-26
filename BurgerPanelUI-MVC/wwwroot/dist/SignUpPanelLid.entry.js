const c=document.getElementById("ja"),r=document.getElementById("voornaam"),l=document.getElementById("achternaam"),u=document.getElementById("email"),m=document.getElementById("geboortedatum"),f=document.getElementById("formId"),E=document.getElementById("codeId"),v=document.getElementById("recruitmentId"),p=document.getElementById("ExtraQuestions"),i=[];let n=0;f.addEventListener("submit",async a=>{if(a.preventDefault(),c.checked)for(let t=0;t<n;t++){const o=document.querySelectorAll(`input[type="radio"][name="SelectedOptions-${t}"]`),d=document.getElementById(`${t}`).dataset.id;o.forEach(s=>{s.checked&&(i.push({OptionId:s.value,QuestionId:d}),console.log(s.value),console.log(d))})}const e={Meedoen:c.checked,Voornaam:r.value,Achternaam:l.value,Email:u.value,Geboortedatum:m.value,Code:E.value,ExtraQuestionsAntwoorden:i};await fetch("/api/Accounts/AanmakenUser",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(e)})});addEventListener("DOMContentLoaded",async a=>{a.preventDefault();const e=await fetch(`/api/Accounts/GetExtraQuestions/${v.value}`,{method:"GET"});if(!e.ok)throw new Error(`HTTP error! status: ${e.status}`);if(e.status!==204){const t=await e.json();let o=document.getElementById("ExtraQuestionsHeader");o.innerHTML="Extra Questions",await y(t)}});async function y(a){for(const e of a){p.insertAdjacentHTML("beforeend",`
    <div class="card mb-3">
        <div class="card-body">
            <label class="form-label fw-bold" data-id="${e.id}" id="${n}">${e.text}</label>
            <div id="option-container-${n}" class="question-container mt-2"></div>
        </div>
    </div>
`);const t=document.getElementById(`option-container-${n}`);if(t)for(const o of e.options)t.insertAdjacentHTML("beforeend",`
            <div class="form-check mb-2">
                <input type="radio" class="form-check-input" id="option-${n}" name="SelectedOptions-${n}" value="${o.id}"/>
                <label class="form-check-label" for="option-${n}">${o.text}</label>
            </div>
        `);n++}}
//# sourceMappingURL=SignUpPanelLid.entry.js.map
