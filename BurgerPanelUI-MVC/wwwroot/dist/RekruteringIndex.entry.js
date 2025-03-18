const r=document.getElementById("SubmitRecruitment");let s=[],l=0,p=0;document.addEventListener("DOMContentLoaded",()=>{var n;(n=document.getElementById("newQuestionBtn"))==null||n.addEventListener("click",u)});function u(){var d;const n=l++,e=document.createElement("div");e.classList.add("card","p-3","mb-3","shadow-sm"),e.dataset.id=n.toString(),e.innerHTML=`
        <div class="row g-2">
            <div class="col-md-8">
                <input type="text" class="form-control question-input mb-2" placeholder="Voer een vraag in">
                <div class="input-group">
                    <input type="text" class="form-control option-input" placeholder="Nieuwe optie">
                    <button class="btn btn-secondary add-option-btn">Toevoegen</button>
                </div>
            </div>
            <div class="col-md-4">
                <div class="options-container border rounded p-2"></div>
         </div>
        </div>
       
    `;const i=e.querySelector(".options-container"),o=e.querySelector(".add-option-btn"),t=e.querySelector(".option-input");o.addEventListener("click",()=>{t.value.trim()!==""&&(m(i,t.value,n),t.value="")}),(d=document.getElementById("questionsContainer"))==null||d.appendChild(e),s.push({id:n,text:"",options:[]})}function m(n,e,i){var c;const o=p++,t=document.createElement("div");t.classList.add("d-flex","align-items-center","mb-2","border","p-2","rounded"),t.dataset.id=o.toString(),t.innerHTML=`
        <span class="flex-grow-1">${e}</span>
        <button class="btn btn-danger btn-sm ms-2 remove-option-btn">X</button>
    `,n.appendChild(t);const d=s.find(a=>a.id===i);d==null||d.options.push({id:o,text:e}),(c=t.querySelector(".remove-option-btn"))==null||c.addEventListener("click",()=>{v(t,i,o)})}function v(n,e,i){n.remove();const o=s.find(t=>t.id===e);o&&(o.options=o.options.filter(t=>t.id!==i))}r.addEventListener("click",async()=>{let n=document.getElementById("Gemeente"),e=document.getElementById("AantalDeelnemers");const i={Gemeente:n.value,SizeOfRecruitment:parseInt(e.value)};(await fetch("/api/Rekrutings/finishRekruitment",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(i)})).ok||console.log("oepsie we have little problem")});
//# sourceMappingURL=RekruteringIndex.entry.js.map
