    using BurgerPanelDomain.Recruitment;
    using BurgerPanelUI_MVC.Models.Dto;

    namespace BurgerPanelUI_MVC.Models;

    public class EnqueteViewModel
    {
        public string EnqueteId { get; set; }
        public bool Published { get; set; }
        public int? AntalDoorgestuurt { get; set; }
        public int? AantalIngevulde { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public List<Question>? Questions { get; set; }
        public List<QuestionStatsDto>? QuestionStats { get; set; }
    }