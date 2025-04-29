import {RecruitmentViewModel} from "../Organization/QuestionGroup";

const finalLotingButton = document.getElementById("FinalLoting") as HTMLButtonElement;
let recruitmentId = document.getElementById("recruitmentId") as HTMLInputElement;

export interface LotingDto {
    name: string,
    lotingId: string
    aantalNietAangemeld: number,
    aantalDeelnemers: number,
    aantalAfgewezen: number
}

addEventListener("DOMContentLoaded", async (e) => {
    e.preventDefault();
    await main();
})

declare var Chart: any;


async function main() {
    const Groep = await fetch(`/api/Organizations/GetQuestionGroups/${recruitmentId.value}`);
    if (!Groep.ok) {
        throw new Error(`HTTP error! status: ${Groep.status}`);
    }
    const lotingDtos: LotingDto[] = await Groep.json();


    const PieChart = document.getElementById("PieChart") as HTMLDivElement;

    let firstLotingGroep = lotingDtos[0]

    PieChart.insertAdjacentHTML('beforeend', `
                    <div id="${firstLotingGroep.lotingId}" style="position: relative; height:250px; display: flex; justify-content: center; align-items: center;">
                    <canvas id="myPieChart" height="250" style="max-width: 100%;"></canvas>
                    </div>
        `);
    await voegPieChartToe(firstLotingGroep, `myPieChart`);
    await laadDeelgroep(`${firstLotingGroep.lotingId}`,firstLotingGroep);

    let LotingGroups = document.getElementById("LotingGroups") as HTMLSelectElement;
    lotingDtos.forEach((lotingDto: LotingDto) => {
        LotingGroups.insertAdjacentHTML("beforeend", `<option value="${lotingDto.lotingId}">${lotingDto.name}</option>`)
    })

    LotingGroups.addEventListener("change", async (e) => {
        let selectedLotingId = LotingGroups.value;
        const selectedLotingGroup = lotingDtos.find(loting => loting.lotingId === selectedLotingId);

        await voegPieChartToe(selectedLotingGroup, `myPieChart`);
        await laadDeelgroep(`${selectedLotingId}`,selectedLotingGroup);
    })


}

export async function laadDeelgroep(id: string,lotingGroup:LotingDto | undefined) {
    const response = await fetch(`/api/Organizations/GetQuestionGroupInformation/${id}`);
    if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
    }
    const body: RecruitmentViewModel[] = await response.json();

    let div = document.getElementById("ExtraInfoDeelGroep") as HTMLDivElement;
    div.style.display = "block";
    div.innerHTML = `
       <h3 class="mt-0 mb-3">${body[0].questionGroupName}</h3>
    <div class="row">
        <div class="col-md-6 pr-md-2">
            <h5>Gekruiste Criteria</h5>
            <ul class="list-group list-group-flush">
                      ${body.map(question => `
                      <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(question.defaultQuestions ?? []).map(q => q.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(question.defaultQuestions ?? []).map(q => (q.optionIds ?? []).map(o => o.text))}</span>
                      </li>
                     `).join('')}
                    </ul>
        </div>
        <div class="col-md-6 pl-md-2">
            <h5>Aangemelde Info</h5>
            <p>Niet Aangemeld : ${lotingGroup?.aantalNietAangemeld ?? "Onbekend"}</p>
            <p>Deelnemers : ${lotingGroup?.aantalDeelnemers ?? "Onbekend"} </p>
            <p>Afgewezen : ${lotingGroup?.aantalAfgewezen ?? "Onbekend"}</p>
        </div>
    </div>
`;
}

(window as any).laadDeelgroep = laadDeelgroep;
let myPieChart: undefined | any;

async function voegPieChartToe(question: LotingDto | undefined, id: string) {

    const canvas = document.getElementById(`${id}`) as HTMLCanvasElement;
    
    if (!canvas) {
        console.error('Canvas element niet gevonden!');
        return;
    }
    if (!question) {
        console.error('Canvas element niet gevonden!');
        return;
    }
    const ctx = canvas.getContext('2d');

    if (myPieChart) {
        // Update bestaande chart i.p.v. nieuwe maken
        myPieChart.data.datasets[0].data = [
            question.aantalNietAangemeld,
            question.aantalDeelnemers,
            question.aantalAfgewezen
        ];
        myPieChart.options.plugins.title.text = question.name;
        myPieChart.update();
    } else {
        myPieChart = new Chart(ctx, {
            type: 'pie', // Type chart
            data: {
                // Labels voor elke slice
                labels: ["niet aangemeld", 'Deelenemers', 'Afgewezen'],
                // Data voor elke slice
                datasets: [{
                    data: [question.aantalNietAangemeld, question.aantalDeelnemers, question.aantalAfgewezen], // 
                    backgroundColor: [     // Kleuren
                        '#36A2EB',
                        '#2ECC71',
                        '#FF3333'
                    ],
                    borderWidth: 1       // Rand dikte
                }]
            },
            options: {
                responsive: true,        // Past zich aan aan schermgrootte
                plugins: {
                    legend: {
                        position: 'bottom', // Dit zet de legende onder de chart
                        align: 'center',   // Centreer de legende
                        labels: {
                            boxWidth: 12,  // Breedte van het kleurvakje
                            padding: 20,  // Ruimte tussen de items
                            font: {
                                size: 12  // Lettergrootte
                            }
                        }
                    },
                    layout: {
                        padding: {
                            top: 20,
                            bottom: 20 // Extra ruimte onderaan voor legende
                        }
                    },
                    title: {
                        display: true,
                        text: `${question.name}` // Titel
                    }
                }
            }
        });
    }
}

finalLotingButton.addEventListener("click", async () => {
    const response = await fetch(`/api/Organizations/startFinalLoting/${recruitmentId.value}`, {
        method: "POST",
    });
    if (!response.ok) {
        const data: string[] = await response.json();

        data.forEach((item) => {
            let lotingPie = document.getElementById(item) as HTMLDivElement;
            lotingPie.insertAdjacentHTML('beforeend', `<p style="color: red;">Niet genoeg deelnemers in deze deelgroep voor de loting.</p>`)
        })
        const ForceLoting = document.getElementById("ForceLoting") as HTMLElement
        ForceLoting.hidden = false
        ForceLoting.addEventListener("click", async () => {
            const responsee = await fetch(`/api/Organizations/ForceFinalLoting/${recruitmentId.value}`, {
                method: "POST",
            })
        })
    }
    window.location.href = (`../Mails/${recruitmentId.value}`)
})





