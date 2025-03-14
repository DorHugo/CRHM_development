const o=document.getElementById("newQuestion"),a=document.getElementById("ExtraQuestions"),n=document.getElementById("addExtraQuestions");let t=0;o==null||o.addEventListener("click",async()=>{a.innerHTML+=`
        <div class="row" id="question-${t}">
    <div class="col-sm">
        <label for="Vraag">Vraag</label>
        <input type="text" id="Vraag-${t}" name="Vraag" class="form-control" required>
    </div>
    <div class="col-sm">
        <label for="Options">Options</label>
        <select id="Options-${t}" name="Options" class="form-control" required>
            <option value="2">2 Options</option>
            <option value="3">3 Options</option>
            <option value="4">4 Options</option>
            <option value="5">5 Options</option>
        </select>
    </div>
</div>`,t++});n==null||n.addEventListener("click",async()=>{let i=[];for(let e=0;e<t;e++){let r=document.getElementById(`Vraag-${e}`),l=document.getElementById(`Options-${e}`),s=[];for(let c in l.options)s.push("1");i.push({QuestionText:r.value,Options:s})}try{(await fetch("/api/Rekrutings/newQuestion",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(i)})).ok}catch(e){console.error("Error submitting questions:",e),alert("An error occurred.")}});
//# sourceMappingURL=RekruteringIndex.entry.js.map
