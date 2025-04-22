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
    main();
})

declare var Chart: any;


async function main() {
    const Groep = await fetch(`/api/Organizations/GetQuestionGroups/${recruitmentId.value}`);
    if (!Groep.ok) {
        throw new Error(`HTTP error! status: ${Groep.status}`);
    }
    const questions: LotingDto[] = await Groep.json();


    const pieChartsRow = document.getElementById("PieChartsRow") as HTMLDivElement;

    for (const [index, question] of questions.entries()) {
        if (index % 3 === 0) {
            const newRow = document.createElement('div');
            newRow.className = 'row mb-4';
            pieChartsRow.appendChild(newRow);
        }

        const currentRow = pieChartsRow.lastElementChild as HTMLDivElement;

        currentRow.insertAdjacentHTML('beforeend', `
            <div class="col-md-4 mb-3">
                    <div id="${question.lotingId}" style="position: relative; height:250px; margin: 0 auto;">
                    <canvas id="myPieChart-${index}" height="250"></canvas>
                </div>
            </div>
        `);

        await voegPieChartToe(question, `myPieChart-${index}`);
    }     
}

async function voegPieChartToe(question:LotingDto, id:string) {

    const canvas = document.getElementById(`${id}`) as HTMLCanvasElement;

    if (!canvas) {
        console.error('Canvas element niet gevonden!');
        return;
    }

    const ctx = canvas.getContext('2d');
    const myPieChart = new Chart(ctx, {
        type: 'pie', // Type chart
        data: {
            // Labels voor elke slice
            labels: ["niet aangemeld", 'Deelenemers', 'Afgewezen'],
            // Data voor elke slice
            datasets: [{
                data: [question.aantalNietAangemeld,question.aantalDeelnemers,question.aantalAfgewezen], // 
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

finalLotingButton.addEventListener("click", async () => {
    const response = await fetch(`/api/Organizations/startFinalLoting/${recruitmentId.value}`, {
        method: "POST",
    });
    if(!response.ok) {
        const data:string[] = await response.json();
    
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





