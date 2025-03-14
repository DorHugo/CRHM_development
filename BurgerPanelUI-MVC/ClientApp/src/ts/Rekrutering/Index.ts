const buttonNewQuestion = document.getElementById("newQuestion");
const extraQuestionsDiv = document.getElementById("ExtraQuestions");


buttonNewQuestion?.addEventListener("click", async () => {
    (extraQuestionsDiv as HTMLDivElement).innerHTML += '' +
        '        <div class="row">\n' +
        '            <div class="col-sm">\n' +
        '                <label for="Vraag">Vraag</label>\n' +
        '                <input type="text" id="Vraag" name="Vraag" class="form-control" required>\n' +
        '            </div>\n' +
        '            <div class="col-sm">\n' +
        '                <label for="Options">Options</label>\n' +
        '                <input type="number" id="Options" name="Options" class="form-control" required>\n' +
        '            </div>\n' +
        '        </div>';
})