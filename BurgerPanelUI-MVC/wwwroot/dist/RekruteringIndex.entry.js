const p=document.getElementById("SubmitRecruitment"),u=document.getElementById("recruitmentId");let a=[],e=0,m=0;document.addEventListener("DOMContentLoaded",async()=>{var n;(n=document.getElementById("newQuestionBtn"))==null||n.addEventListener("click",v)});async function v(){const n={Id:e.toString(),Text:"",Options:[]};a.push(n),document.getElementById("questionsContainer").insertAdjacentHTML("beforeend",`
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
    `);const o=document.getElementById(`vraag-${e}`);o.addEventListener("change",async d=>{d.preventDefault(),a.forEach(t=>{const s=o.dataset.id;t.Id==s&&(t.Text=o.value)})});const i=document.getElementById(`optionToevoegen-${e}`);i.addEventListener("click",async d=>{d.preventDefault();const t=i.name,s=document.getElementById(`optionText-${t}`);a.forEach(c=>{var l;c.Id==t&&((l=c.Options)==null||l.push({Id:m.toString(),Text:s.value}),document.getElementById(`optionContainer-${t}`).insertAdjacentHTML("beforeend",`
            <div class="d-flex align-items-center mb-2 border p-2 rounded" data-id="1">
               <span class="flex-grow-1">${s.value}</span>
            </div>
            `),m++)})}),e++}p.addEventListener("click",async()=>{const n=await fetch(`/api/Organization/AddExtraQuestions/${u.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(a)});if(!n.ok)throw console.error("Failed to save extra question:",n.statusText),new Error("Failed to save extra question");let r=document.getElementById("Gemeente"),o=document.getElementById("AantalDeelnemers");const i={Gemeente:r.value,SizeOfRecruitment:parseInt(o.value)},t=await(await fetch(`/api/Organization/finishRekruitment/${u.value}`,{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(i)})).json();t.redirectUrl?window.location.href=t.redirectUrl:console.error("No redirect URL provided")});
//# sourceMappingURL=RekruteringIndex.entry.js.map
