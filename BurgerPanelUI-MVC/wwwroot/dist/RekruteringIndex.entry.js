const p=document.getElementById("SubmitRecruitment"),u=document.getElementById("recruitmentId");let a=[],e=0,m=0;document.addEventListener("DOMContentLoaded",async()=>{var t;(t=document.getElementById("newQuestionBtn"))==null||t.addEventListener("click",v)});async function v(){const t={Id:e.toString(),Text:"",Options:[]};a.push(t),document.getElementById("questionsContainer").insertAdjacentHTML("beforeend",`
     <div class="card p-3 mb-3 shadow-sm">
        <div class="row g-2">
            <div class="col-md-8">
                <input type="text" class="form-control mb-2" id="vraag-${e}" data-Id="${e}" placeholder="Voer een vraag in">
                <div class="input-group">
                    <input type="text" class="form-control" id="optionText-${e}"  placeholder="Nieuwe optie">
                    <button class="btn btn-secondary" id="optionToevoegen-${e}" name="${e}">Toevoegen</button>
                </div>
            </div>
            <div class="col-md-4">
                <div class="border rounded p-2" id="optionContainer-${e}"></div>
            </div>
            <div class="col-md-12">
                <button class="btn btn-danger btn-sm remove-question-btn">Verwijder vraag</button>
            </div>
        </div>
    </div>
    `);const i=document.getElementById(`vraag-${e}`);i.addEventListener("change",async n=>{n.preventDefault(),a.forEach(o=>{const d=i.dataset.id;o.Id==d&&(o.Text=i.value)})});const s=document.getElementById(`optionToevoegen-${e}`);s.addEventListener("click",async n=>{n.preventDefault();const o=s.name,d=document.getElementById(`optionText-${o}`);a.forEach(c=>{var l;c.Id==o&&((l=c.Options)==null||l.push({Id:m.toString(),Text:d.value}),document.getElementById(`optionContainer-${o}`).insertAdjacentHTML("beforeend",`
            <div class="d-flex align-items-center mb-2 border p-2 rounded" data-id="1">
               <span class="flex-grow-1">${d.value}</span>
            </div>
            `),m++)})}),e++}p.addEventListener("click",async()=>{const t=await fetch(`/api/Rekrutings/AddExtraQuestions/${u.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(a)});if(!t.ok)throw console.error("Failed to save extra question:",t.statusText),new Error("Failed to save extra question");let r=document.getElementById("Gemeente"),i=document.getElementById("AantalDeelnemers");const s={Gemeente:r.value,SizeOfRecruitment:parseInt(i.value)},n=await fetch(`/api/Rekrutings/finishRekruitment/${u.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(s)});n.ok?console.log("Recruitment saved successfully!"):console.error("Failed to save recruitment:",n.statusText)});
//# sourceMappingURL=RekruteringIndex.entry.js.map
