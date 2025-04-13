import{M as p}from"./assets/bootstrap.esm-DXdCWnwj.js";const v=document.getElementById("SubmitRecruitment"),l=document.getElementById("recruitmentId");let s=[],e=0,u=0;document.addEventListener("DOMContentLoaded",async()=>{var n;(n=document.getElementById("newQuestionBtn"))==null||n.addEventListener("click",g)});async function g(){const n={Id:e.toString(),Text:"",Options:[]};s.push(n),document.getElementById("questionsContainer").insertAdjacentHTML("beforeend",`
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
    `);const o=document.getElementById(`vraag-${e}`);o.addEventListener("change",async i=>{i.preventDefault(),s.forEach(t=>{const a=o.dataset.id;t.Id==a&&(t.Text=o.value)})});const d=document.getElementById(`optionToevoegen-${e}`);d.addEventListener("click",async i=>{i.preventDefault();const t=d.name,a=document.getElementById(`optionText-${t}`);s.forEach(r=>{var c;r.Id==t&&((c=r.Options)==null||c.push({Id:u.toString(),Text:a.value}),document.getElementById(`optionContainer-${t}`).insertAdjacentHTML("beforeend",`
            <div class="d-flex align-items-center mb-2 border p-2 rounded" data-id="1">
               <span class="flex-grow-1">${a.value}</span>
            </div>
            `),u++)})}),e++}v.addEventListener("click",async()=>{let n=document.getElementById("loadingModal");if(new p(n).show(),e!=0){const t=await fetch(`/api/Organizations/AddExtraQuestions/${l.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(s)});if(!t.ok)throw console.error("Failed to save extra question:",t.statusText),new Error("Failed to save extra question")}let o=document.getElementById("Gemeente"),d=document.getElementById("AantalDeelnemers");const i={Gemeente:o.value,SizeOfRecruitment:parseInt(d.value)};await fetch(`/api/Organizations/finishRekruitment/${l.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(i)}),window.location.href="../Codes"});
//# sourceMappingURL=RekruteringIndex.entry.js.map
