export interface Announcement {
    Title: string;
    Description: string;
    PanelId: string;
}

export interface BindingTimeLineDto {
    selectId: string;
    selectName: string;
}

export interface ITimeLineDto {
    title: string;
    context: string;
    postTime: Date;
    bindingId: string;
    bindingName: string;
}