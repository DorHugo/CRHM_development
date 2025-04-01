document.getElementById("deelgroep");addEventListener("DOMContentLoaded",async e=>{e.preventDefault(),s()});async function s(){let e=document.getElementById("recruitmentId");const t=await fetch(`/api/Lotings/GetQuestionGroups/${e.value}`);if(!t.ok)throw new Error(`HTTP error! status: ${t.status}`);const n=await t.json(),a=document.getElementById("PieChartsRow");for(const[o,r]of n.entries()){if(o%3===0){const i=document.createElement("div");i.className="row mb-4",a.appendChild(i)}a.lastElementChild.insertAdjacentHTML("beforeend",`
            <div class="col-md-4 mb-3">
                    <div style="position: relative; height:250px; margin: 0 auto;">
                    <canvas id="myPieChart-${o}" height="250"></canvas>
                </div>
            </div>
        `),await d(r,`myPieChart-${o}`)}}async function d(e,t){const n=document.getElementById(`${t}`);if(!n){console.error("Canvas element niet gevonden!");return}const a=n.getContext("2d");new Chart(a,{type:"pie",data:{labels:["Niet Aangemeld","Deelenemers","Afgewezen"],datasets:[{data:[e.aantalNietAangemeld,e.aantalDeelnemers,e.aantalAfgewezen],backgroundColor:["#FF6384","#36A2EB","#FFCE56"],borderWidth:1}]},options:{responsive:!0,plugins:{legend:{position:"bottom",align:"start",labels:{boxWidth:12,padding:10,font:{size:12},usePointStyle:!0,pointStyle:"circle"},rt1:!1}},title:{display:!0,text:`${e.name}`},layout:{padding:{left:10,bottom:20}}}})}
//# sourceMappingURL=Loting.entry.js.map
