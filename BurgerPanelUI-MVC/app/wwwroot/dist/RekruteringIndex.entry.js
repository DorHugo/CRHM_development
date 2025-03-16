const i=document.getElementById("newQuestion"),u=document.getElementById("ExtraQuestions"),r=document.getElementById("addExtraQuestions"),a=document.getElementById("Submit");let n=0;i==null||i.addEventListener("click",async()=>{u.innerHTML+=`
        <div class="row" id="question-${n}">
    <div class="col-sm">
        <label for="Vraag">Vraag</label>
        <input type="text" id="Vraag-${n}" name="Vraag" class="form-control" required>
    </div>
    <div class="col-sm">
        <label for="Options">Options</label>
        <select id="Options-${n}" name="Options" class="form-control" required>
            <option value="2">2 Options</option>
            <option value="3">3 Options</option>
            <option value="4">4 Options</option>
            <option value="5">5 Options</option>
        </select>
    </div>
</div>`,n++});a==null||a.addEventListener("click",async()=>{const o=prompt("Geef een naam voor de questiongroup");if(!o){alert("Geef een naam voor de questiongroup");return}const e={name:o};try{const t=await fetch("/api/Rekrutings/AddQuestionGroup",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(e)});if(!t.ok)throw new Error(`Fout bij het toevoegen van QuestionGroup ${t.status}`);const s=await t.json();alert(`QuestionGroup '${s.name}' successvol toegevoegd!`)}catch{console.error("Fout bij verzenden"),alert("Er is een fout bij het toevoegen van QuestionGroup opgetreden")}});r==null||r.addEventListener("click",async()=>{let o=[];for(let e=0;e<n;e++){let t=document.getElementById(`Vraag-${e}`),s=document.getElementById(`Options-${e}`),l=[];for(let c in s.options)l.push("1");o.push({QuestionText:t.value,Options:l})}try{(await fetch("/api/Rekrutings/NewQuestion",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(o)})).ok}catch(e){console.error("Error submitting questions:",e),alert("An error occurred.")}});
//# sourceMappingURL=RekruteringIndex.entry.js.map
