namespace BurgerPanelUI_MVC.Models.Dto;

public class GemeenteGegevensDto
{
        public int CollectiveHouseholdMember { get; set; }
        public int OtherPersonInHousehold { get; set; }
        public int ResidentOtherPerson { get; set; }
        public int ChildWithUnmarriedCouple { get; set; }
        public int UnmarriedWithoutChildren { get; set; }
        public int UnmarriedWithChildren { get; set; }
        public int ChildAtMarriedCouple { get; set; }
        public int MarriedWithoutChildren { get; set; }
        public int MarriedWithChildren { get; set; }
        public int ChildrenWithSingleParent { get; set; }
        public int SingleParentHouseholds { get; set; }
        public int AloneLivingHouseholds { get; set; }
        public int Age0To19 { get; set; }
        public int Age20To39 { get; set; }
        public int Age40To59 { get; set; }
        public int Age60To79 { get; set; }
        public int Age80Plus { get; set; }
        public int NonEuHeritage { get; set; }
        public int EuHeritage { get; set; }
        public int BelgianHeritage { get; set; }
        public int NietEuropeseNationaliteit { get; set; }
        public int EuropeseNationaliteit { get; set; }
        public int NietBelgischeNationaliteit { get; set; }
        public int BelgischeNationaliteit { get; set; }
        public int TotalResidents { get; set; }
        public int[] MenAndWomen { get; set; }
    
}