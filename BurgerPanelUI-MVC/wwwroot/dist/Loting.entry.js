function m(){return document.getElementById("recruitmentId").value}async function r(e){const t=await fetch(`${e}`);if(!t.ok)throw new Error(`HTTP error! status: ${t.status}`);return await t.json()}let s;async function p(e,t,n){const a=document.getElementById("myPieChart");if(!a){console.error("Canvas element niet gevonden!");return}const l=a.getContext("2d");s=new Chart(l,{type:"pie",data:{labels:t,datasets:[{data:e,backgroundColor:["#36A2EB","#2ECC71","#FF3333"],borderWidth:1}]},options:{responsive:!0,plugins:{legend:{position:"bottom",align:"center",labels:{boxWidth:12,padding:20,font:{size:12}}},layout:{padding:{top:20,bottom:20}},title:{display:!0,text:`${n}`}}}})}async function c(e,t){s.data.datasets[0].data=e,s.options.plugins.title.text=t,s.update()}let i=[];async function f(){i=await r(`/api/Organizations/GetQuestionGroups/${m()}`);let e=[i[0].aantalDeelnemers,i[0].aantalAfgewezen,i[0].aantalNietAangemeld],t=["aantal Deelnemerts","aantal Afgewezen","aantal Niet Aangemeld"],n=i[0].name;await p(e,t,n),await d(i[0]),i.forEach(a=>{y({text:a.name,value:a.lotingId})})}async function d(e){let t=await r(`/api/Organizations/GetQuestionGroupInformation/${e.lotingId}`),n=document.getElementById("ExtraInfoDeelGroep");n.style.display="block",n.innerHTML=`
       <h3 class="mt-0 mb-3">${t[0].questionGroupName}</h3>
    <div class="row">
        <div class="col-md-6 pr-md-2">
            <h5>Gekruiste Criteria</h5>
            <ul class="list-group list-group-flush">
                      ${t.map(a=>`
                      <li class="list-group-item d-flex justify-content-between align-items-center">
                        <span>${(a.defaultQuestions??[]).map(l=>l.questionText)}</span>
                        <span class="badge bg-primary rounded-pill">${(a.defaultQuestions??[]).map(l=>(l.optionIds??[]).map(u=>u.text))}</span>
                      </li>
                     `).join("")}
                    </ul>
        </div>
        <div class="col-md-6 pl-md-2">
            <h5>Aangemelde Info</h5>
            <p>Niet Aangemeld : ${(e==null?void 0:e.aantalNietAangemeld)??"Onbekend"}</p>
            <p>Deelnemers : ${(e==null?void 0:e.aantalDeelnemers)??"Onbekend"} </p>
            <p>Afgewezen : ${(e==null?void 0:e.aantalAfgewezen)??"Onbekend"}</p>
        </div>
    </div>
`}async function g(e){let t=i.find(l=>l.lotingId===e),n=[t.aantalDeelnemers,t.aantalAfgewezen,t.aantalNietAangemeld],a=t.name;await c(n,a),await d(t)}async function y(e){document.getElementById("LotingGroups").insertAdjacentHTML("beforeend",`<option value="${e.value}">${e.text}</option>`)}f();let o=document.getElementById("LotingGroups");o.addEventListener("change",async e=>{e.preventDefault(),await g(o.value)});
//# sourceMappingURL=Loting.entry.js.map
