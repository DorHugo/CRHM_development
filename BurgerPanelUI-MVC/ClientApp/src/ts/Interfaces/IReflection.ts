
export interface QuestionStats {
    questionId?: string;
    questionText?: string;
    totalAnswers: number;
    options: OptionStats[];
}

export interface OptionStats {
    optionText?: string;
    amountChosen: number;
}