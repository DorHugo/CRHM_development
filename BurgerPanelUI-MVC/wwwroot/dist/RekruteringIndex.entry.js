const p=document.getElementById("SubmitRecruitment"),r=document.getElementById("recruitmentId");let s=[],e=0,m=0;document.addEventListener("DOMContentLoaded",async()=>{var t;(t=document.getElementById("newQuestionBtn"))==null||t.addEventListener("click",v)});async function v(){const t={Id:e.toString(),Text:"",Options:[]};s.push(t),document.getElementById("questionsContainer").insertAdjacentHTML("beforeend",`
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
    `);const o=document.getElementById(`vraag-${e}`);o.addEventListener("change",async a=>{a.preventDefault(),s.forEach(n=>{const d=o.dataset.id;n.Id==d&&(n.Text=o.value)})});const i=document.getElementById(`optionToevoegen-${e}`);i.addEventListener("click",async a=>{a.preventDefault();const n=i.name,d=document.getElementById(`optionText-${n}`);s.forEach(l=>{var u;l.Id==n&&((u=l.Options)==null||u.push({Id:m.toString(),Text:d.value}),document.getElementById(`optionContainer-${n}`).insertAdjacentHTML("beforeend",`
            <div class="d-flex align-items-center mb-2 border p-2 rounded" data-id="1">
               <span class="flex-grow-1">${d.value}</span>
            </div>
            `),m++)})}),e++}p.addEventListener("click",async()=>{const t=await fetch(`/api/Rekrutings/AddExtraQuestions/${r.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(s)});if(!t.ok)throw console.error("Failed to save extra question:",t.statusText),new Error("Failed to save extra question");let c=document.getElementById("Gemeente"),o=document.getElementById("AantalDeelnemers");const i={Gemeente:c.value,SizeOfRecruitment:parseInt(o.value)};await fetch(`/api/Rekrutings/finishRekruitment/${r.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(i)}),window.location.href=`/Codes/${r.value}`});
//# sourceMappingURL=RekruteringIndex.entry.js.map
