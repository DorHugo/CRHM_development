addEventListener("DOMContentLoaded",async t=>{t.preventDefault(),e()});async function e(){document.getElementById("recruitmentId");const t=await fetch("/api/Lo",{method:"POST"});if(!t.ok)throw new Error(`HTTP error! status: ${t.status}`);await t.json()}
//# sourceMappingURL=Loting.entry.js.map
