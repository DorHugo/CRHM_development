const n=document.getElementById("newQuestion"),e=document.getElementById("ExtraQuestions");n==null||n.addEventListener("click",async()=>{e.innerHTML+=`        <div class="row">
            <div class="col-sm">
                <label for="Vraag">Vraag</label>
                <input type="text" id="Vraag" name="Vraag" class="form-control" required>
            </div>
            <div class="col-sm">
                <label for="Options">Options</label>
                <input type="number" id="Options" name="Options" class="form-control" required>
            </div>
        </div>`});
//# sourceMappingURL=RekruteringIndex.entry.js.map
