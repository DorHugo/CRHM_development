const i=document.getElementById("newQuestion"),r=document.getElementById("ExtraQuestions"),l=document.getElementById("addExtraQuestions"),a=document.getElementById("SubmitRecruitment");let t=0;i==null||i.addEventListener("click",async()=>{r.insertAdjacentHTML("beforeend",`
<div class="row" id="question-${t}">$<div class="col-sm">
        <label for="Vraag-${t}">Vraag</label>
        <input type="text" id="Vraag-${t}" name="Vraag-${t}" class="form-control" required>
    </div>
    <div class="col-sm">
        <label for="Options-${t}">Options</label>
        <select id="Options-${t}" name="Options" class="form-control" required>
        </select>
    </div>
    <div class="col-sm">
        <button type="button" class="btn btn-success ms-2" id="">add Option</button>
    </div>
    </div>`),t++});l==null||l.addEventListener("click",async()=>{let n=[];for(let e=0;e<t;e++){let s=document.getElementById(`Vraag-${e}`);document.getElementById(`Options-${e}`);let o=[];o.push("1"),n.push({QuestionText:s.value,Options:o})}try{(await fetch("/api/Rekrutings/NewQuestion",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(n)})).ok}catch(e){console.error("Error submitting questions:",e),alert("An error occurred.")}});a.addEventListener("click",async()=>{let n=document.getElementById("Gemeente"),e=document.getElementById("AantalDeelnemers");const s={Gemeente:n.value,SizeOfRecruitment:parseInt(e.value)};(await fetch("/api/Rekrutings/finishRekruitment",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(s)})).ok||console.log("oepsie we have little problem")});
//# sourceMappingURL=RekruteringIndex.entry.js.map
