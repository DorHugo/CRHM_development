const p=document.getElementById("FinalLoting");let r=document.getElementById("recruitmentId");addEventListener("DOMContentLoaded",async e=>{e.preventDefault(),await f()});async function f(){const e=await fetch(`/api/Organizations/GetQuestionGroups/${r.value}`);if(!e.ok)throw new Error(`HTTP error! status: ${e.status}`);const t=await e.json(),a=document.getElementById("PieChart");let n=t[0];a.insertAdjacentHTML("beforeend",`
                    <div id="${n.lotingId}" style="position: relative; height:250px; display: flex; justify-content: center; align-items: center;">
                    <canvas id="myPieChart" height="250" style="max-width: 100%;"></canvas>
                    </div>
        `),await m(n,"myPieChart"),await c(`${n.lotingId}`,n);let i=document.getElementById("LotingGroups");t.forEach(s=>{i.insertAdjacentHTML("beforeend",`<option value="${s.lotingId}">${s.name}</option>`)}),i.addEventListener("change",async s=>{let o=i.value;const l=t.find(g=>g.lotingId===o);await m(l,"myPieChart"),await c(`${o}`,l)})}async function c(e,t){const a=await fetch(`/api/Organizations/GetQuestionGroupInformation/${e}`);if(!a.ok)throw new Error(`HTTP error! status: ${a.status}`);const n=await a.json();let i=document.getElementById("ExtraInfoDeelGroep");i.style.display="block",i.innerHTML=`
       <h3 class="mt-0 mb-3">${n[0].questionGroupName}</h3>
    <div class="row">
        <div class="col-md-6 pr-md-2">
            <h5>Gekruiste Criteria</h5>
            <ul class="list-group list-group-flush">
                      ${n.map(s=>`
                      <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(s.defaultQuestions??[]).map(o=>o.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(s.defaultQuestions??[]).map(o=>(o.optionIds??[]).map(l=>l.text))}</span>
                      </li>
                     `).join("")}
                    </ul>
        </div>
        <div class="col-md-6 pl-md-2">
            <h5>Aangemelde Info</h5>
            <p>Niet Aangemeld : ${(t==null?void 0:t.aantalNietAangemeld)??"Onbekend"}</p>
            <p>Deelnemers : ${(t==null?void 0:t.aantalDeelnemers)??"Onbekend"} </p>
            <p>Afgewezen : ${(t==null?void 0:t.aantalAfgewezen)??"Onbekend"}</p>
        </div>
    </div>
`}window.laadDeelgroep=c;let d;async function m(e,t){const a=document.getElementById(`${t}`);if(!a){console.error("Canvas element niet gevonden!");return}if(!e){console.error("Canvas element niet gevonden!");return}const n=a.getContext("2d");d?(d.data.datasets[0].data=[e.aantalNietAangemeld,e.aantalDeelnemers,e.aantalAfgewezen],d.options.plugins.title.text=e.name,d.update()):d=new Chart(n,{type:"pie",data:{labels:["niet aangemeld","Deelenemers","Afgewezen"],datasets:[{data:[e.aantalNietAangemeld,e.aantalDeelnemers,e.aantalAfgewezen],backgroundColor:["#36A2EB","#2ECC71","#FF3333"],borderWidth:1}]},options:{responsive:!0,plugins:{legend:{position:"bottom",align:"center",labels:{boxWidth:12,padding:20,font:{size:12}}},layout:{padding:{top:20,bottom:20}},title:{display:!0,text:`${e.name}`}}}})}p.addEventListener("click",async()=>{const e=await fetch(`/api/Organizations/startFinalLoting/${r.value}`,{method:"POST"});if(!e.ok){(await e.json()).forEach(n=>{document.getElementById(n).insertAdjacentHTML("beforeend",'<p style="color: red;">Niet genoeg deelnemers in deze deelgroep voor de loting.</p>')});const a=document.getElementById("ForceLoting");a.hidden=!1,a.addEventListener("click",async()=>{await fetch(`/api/Organizations/ForceFinalLoting/${r.value}`,{method:"POST"})})}window.location.href=`../Mails/${r.value}`});
//# sourceMappingURL=Loting.entry.js.map
