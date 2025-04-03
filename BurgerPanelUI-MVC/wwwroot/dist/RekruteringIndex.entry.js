const r=document.getElementById("SubmitRecruitment"),c=document.getElementById("recruitmentId");let s=[],e=0,p=0;document.addEventListener("DOMContentLoaded",async()=>{var t;(t=document.getElementById("newQuestionBtn"))==null||t.addEventListener("click",v)});async function v(){const t={Id:e.toString(),Text:"",Options:[]};s.push(t),document.getElementById("questionsContainer").insertAdjacentHTML("beforeend",`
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
    `);const o=document.getElementById(`vraag-${e}`);o.addEventListener("change",async a=>{a.preventDefault(),s.forEach(n=>{const d=o.dataset.id;n.Id==d&&(n.Text=o.value)})});const i=document.getElementById(`optionToevoegen-${e}`);i.addEventListener("click",async a=>{a.preventDefault();const n=i.name,d=document.getElementById(`optionText-${n}`);s.forEach(u=>{var m;u.Id==n&&((m=u.Options)==null||m.push({Id:p.toString(),Text:d.value}),document.getElementById(`optionContainer-${n}`).insertAdjacentHTML("beforeend",`
            <div class="d-flex align-items-center mb-2 border p-2 rounded" data-id="1">
               <span class="flex-grow-1">${d.value}</span>
            </div>
            `),p++)})}),e++}r.addEventListener("click",async()=>{if(r.disabled=!0,e!=0){const i=await fetch(`/api/Rekrutings/AddExtraQuestions/${c.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(s)});if(!i.ok)throw console.error("Failed to save extra question:",i.statusText),r.disabled=!1,new Error("Failed to save extra question")}let t=document.getElementById("Gemeente"),l=document.getElementById("AantalDeelnemers");const o={Gemeente:t.value,SizeOfRecruitment:parseInt(l.value)};await fetch(`/api/Rekrutings/finishRekruitment/${c.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(o)}),window.location.href=`/Codes/${c.value}`});
//# sourceMappingURL=RekruteringIndex.entry.js.map
