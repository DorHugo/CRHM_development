export function GetRecruitmentId(): string {
    let recruitmentId = document.getElementById("recruitmentId") as HTMLInputElement;
    return recruitmentId.value;
}

export function GetPanelId(): string {
    let panelId = document.getElementById("panelId") as HTMLInputElement;
    return panelId.value;
}
