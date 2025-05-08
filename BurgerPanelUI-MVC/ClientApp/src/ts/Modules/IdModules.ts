
export function GetRecruitmentId():string {
    let recruitmentId = document.getElementById("recruitmentId") as HTMLInputElement;
    return recruitmentId.value;
}
