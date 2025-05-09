function s(){return document.getElementById("recruitmentId").value}async function c(t){let e=await fetch(`${t}`,{method:"POST"});return e.ok?null:await e.json()}async function d(t){let e=await fetch(`${t}`);if(!e.ok)throw new Error(`HTTP error! status: ${e.status}`);return await e.json()}let o;async function p(t,e,n){const a=document.getElementById("myPieChart");if(!a){console.error("Canvas element niet gevonden!");return}const l=a.getContext("2d");o=new Chart(l,{type:"pie",data:{labels:e,datasets:[{data:t,backgroundColor:["#36A2EB","#2ECC71","#FF3333"],borderWidth:1}]},options:{responsive:!0,plugins:{legend:{position:"bottom",align:"center",labels:{boxWidth:12,padding:20,font:{size:12}}},layout:{padding:{top:20,bottom:20}},title:{display:!0,text:`${n}`}}}})}async function f(t,e){o.data.datasets[0].data=t,o.options.plugins.title.text=e,o.update()}let i=[];async function g(){i=await d(`/api/Organizations/GetQuestionGroups/${s()}`);let t=[i[0].aantalDeelnemers,i[0].aantalAfgewezen,i[0].aantalNietAangemeld],e=["aantal Deelnemerts","aantal Afgewezen","aantal Niet Aangemeld"],n=i[0].name;await p(t,e,n),await u(i[0]),i.forEach(a=>{h({text:a.name,value:a.lotingId})})}async function u(t){let e=await d(`/api/Organizations/GetQuestionGroupInformation/${t.lotingId}`),n=document.getElementById("ExtraInfoDeelGroep");n.style.display="block",n.innerHTML=`
       <h3 class="mt-0 mb-3">${e[0].questionGroupName}</h3>
    <div class="row">
        <div class="col-md-6 pr-md-2">
            <h5>Gekruiste Criteria</h5>
            <ul class="list-group list-group-flush">
                      ${e.map(a=>`
                      <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(a.defaultQuestions??[]).map(l=>l.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(a.defaultQuestions??[]).map(l=>(l.optionIds??[]).map(m=>m.text))}</span>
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
`}async function y(t){let e=i.find(l=>l.lotingId===t),n=[e.aantalDeelnemers,e.aantalAfgewezen,e.aantalNietAangemeld],a=e.name;await f(n,a),await u(e)}async function w(){if(await c(`/api/Organizations/startFinalLoting/${s()}`)==null){window.location.href=`../Mails/${s}`;return}}async function h(t){document.getElementById("LotingGroups").insertAdjacentHTML("beforeend",`<option value="${t.value}">${t.text}</option>`)}g();let r=document.getElementById("LotingGroups");r.addEventListener("change",async t=>{t.preventDefault(),await y(r.value)});let I=document.getElementById("FinalLoting");I.addEventListener("click",async t=>{t.preventDefault(),await w()});
//# sourceMappingURL=Loting.entry.js.map
