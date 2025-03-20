const r=document.getElementById("deelgroe"),c=document.getElementById("plaatsVragen"),d=document.getElementById("plaatsExtraVragen");addEventListener("DOMContentLoaded",async e=>{e.preventDefault(),l(),u(),f()});async function l(){let e=document.getElementById("recruitmentId");const o=await fetch(`/api/Lotings/GetQuestionGroups/${e.value}`);if(!o.ok)throw new Error(`HTTP error! status: ${o.status}`);const t=await o.json();for(const n of t)r.insertAdjacentHTML("beforeend",`
            <label>${n.deelgroepNaam}</label>
    `)}let a=0,s=0;async function u(){const e=await fetch("/api/Rekrutings/DefaultQuestion");if(!e.ok)throw new Error(`Fout bij het ophalen van QuestionGroup ${e.status}`);const o=await e.json();for(const t of o){c.insertAdjacentHTML("beforebegin",`
                <label id="Question-${a}" data-question-id="${t.questionId}">${t.questionText}</label>
                <div id="question-container-${a}" class="question-container"></div>
            `);const n=document.getElementById(`question-container-${a}`);if(n)for(const i of t.optionIds)n.insertAdjacentHTML("beforeend",`
                        <div class="form-check">
                            <input type="radio" class="form-check-input" id="option-${a}" name="SelectedOptions-${a}" value="${i.optionIds}"/>
                            <label class="form-check-label" for="option-${a}">${i.text}</label>
                        </div>
                    `);a++}}async function f(){const e=await fetch(`/api/Accounts/GetExtraQuestions/${rekruitmentId.value}`,{method:"GET"});if(!e.ok)throw new Error(`HTTP error! status: ${e.status}`);const o=await e.json();for(const t of o){d.insertAdjacentHTML("beforeend",`
    <div class="card mb-3">
        <div class="card-body">
            <label class="form-label fw-bold" data-id="${t.id}" id="${s}">${t.text}</label>
            <div id="option-container-${s}" class="question-container mt-2"></div>
        </div>
    </div>
`);const n=document.getElementById(`option-container-${s}`);if(n)for(const i of t.options)n.insertAdjacentHTML("beforeend",`
            <div class="form-check mb-2">
                <input type="radio" class="form-check-input" id="option-${s}" name="SelectedOptions-${s}" value="${i.id}"/>
                <label class="form-check-label" for="option-${s}">${i.text}</label>
            </div>
        `);s++}}
//# sourceMappingURL=Loting.entry.js.map
