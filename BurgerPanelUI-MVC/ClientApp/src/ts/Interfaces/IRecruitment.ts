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

export interface ProvincieInCijfersDto {
    collectiveHouseholdMember: number;
    otherPersonInHousehold: number;
    residentOtherPerson: number;
    childWithUnmarriedCouple: number;
    unmarriedWithoutChildren: number;
    unmarriedWithChildren: number;
    childAtMarriedCouple: number;
    marriedWithoutChildren: number;
    marriedWithChildren: number;
    childrenWithSingleParent: number;
    singleParentHouseholds: number;
    aloneLivingHouseholds: number;
    age0To19: number;
    age20To39: number;
    age40To59: number;
    age60To79: number;
    age80Plus: number;
    nonEuHeritage: number;
    euHeritage: number;
    belgianHeritage: number;
    nietEuropeseNationaliteit: number;
    EuropeseNationaliteit: number;
    nietBelgischeNationaliteit: number;
    BelgischeNationaliteit: number;
    amountOfResidents: number;
    amountOfMenAndWomen: [number, number]; // [men, women]
}
