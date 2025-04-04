const r=document.getElementById("deelgroep"),c=document.getElementById("plaatsVragen"),d=document.getElementById("plaatsExtraVragen"),l=document.getElementById("recruitmentId");addEventListener("DOMContentLoaded",async e=>{e.preventDefault(),u(),f(),m()});async function u(){let e=document.getElementById("recruitmentId");const n=await fetch(`/api/Lotings/GetQuestionGroups/${e.value}`);if(!n.ok)throw new Error(`HTTP error! status: ${n.status}`);const t=await n.json();for(const o of t)r.insertAdjacentHTML("beforeend",`
            <label>${o.name}</label>
    `)}let a=0,i=0;async function f(){const e=await fetch("/api/Rekrutings/DefaultQuestion");if(!e.ok)throw new Error(`Fout bij het ophalen van QuestionGroup ${e.status}`);const n=await e.json();for(const t of n){c.insertAdjacentHTML("beforebegin",`
                <label id="Question-${a}" data-question-id="${t.questionId}">${t.questionText}</label>
                <div id="question-container-${a}" class="question-container"></div>
            `);const o=document.getElementById(`question-container-${a}`);if(o)for(const s of t.optionIds)o.insertAdjacentHTML("beforeend",`
                        <div class="form-check">
                            <input type="radio" class="form-check-input" id="option-${a}" name="SelectedOptions-${a}" value="${s.optionIds}"/>
                            <label class="form-check-label" for="option-${a}">${s.text}</label>
                        </div>
                    `);a++}}async function m(){const e=await fetch(`/api/Accounts/GetExtraQuestions/${l.value}`,{method:"GET"});if(!e.ok)throw new Error(`HTTP error! status: ${e.status}`);const n=await e.json();for(const t of n){d.insertAdjacentHTML("beforeend",`
    <div class="card mb-3">
        <div class="card-body">
            <label class="form-label fw-bold" data-id="${t.id}" id="${i}">${t.text}</label>
            <div id="option-container-${i}" class="question-container mt-2"></div>
        </div>
    </div>
`);const o=document.getElementById(`option-container-${i}`);if(o)for(const s of t.options)o.insertAdjacentHTML("beforeend",`
            <div class="form-check mb-2">
                <input type="radio" class="form-check-input" id="option-${i}" name="SelectedOptions-${i}" value="${s.id}"/>
                <label class="form-check-label" for="option-${i}">${s.text}</label>
            </div>
        `);i++}}
//# sourceMappingURL=Loting.entry.js.map
