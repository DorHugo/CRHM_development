const makeNewTimeLine = document.getElementById("createPost") as HTMLButtonElement;


const title = document.getElementById("newItemTitle") as HTMLInputElement;
const datum = document.getElementById("newItemDate") as HTMLInputElement;
const context = document.getElementById("newItemContent") as HTMLInputElement;

const mainTimeline = document.getElementById("timeline") as HTMLDivElement;
makeNewTimeLine.addEventListener("click", async (e) => {
    e.preventDefault();
    
    mainTimeline.insertAdjacentHTML("beforeend", `
    <div class="timeline-5 right-5">
            <div class="card">
              <div class="card-body p-4">
                <h5>${title.value}</h5>
                <span class="small text-muted"><i class="fas fa-clock me-1"></i>${datum.value}</span>
                <p class="mt-2 mb-0">${context.value}</p>
              </div>
            </div>
          </div>
    `)
    
})