export interface LotingDto {
    name: string,
    lotingId: string
    aantalNietAangemeld: number,
    aantalDeelnemers: number,
    aantalAfgewezen: number
}

export interface RecruitmentDto {
    recruitmentId?: string | null;
    gemeente?: string | null;
    sizeOfRecruitment?: number | null;
    questionGroupName?: string | null;
    questionGroupPercentage?: number | null;
    defaultQuestions?: QuestionDto[] | null;
    extraQuestions?: OptionsDto[] | null;
}

export interface QuestionDto {
    questionId: string | null;
    questionText?: string | null;
    optionIds?: OptionsDto[] | null;
}

export interface OptionsDto {
    text?: string | null;
    optionIds?: string | null;
}

export interface SelectOption {
    value: string;
    text: string;
}

export interface CodesDto {
    code: string;
    used: boolean;
}