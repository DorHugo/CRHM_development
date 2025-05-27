using System.ComponentModel.DataAnnotations;
using Microsoft.IdentityModel.Tokens;

namespace BurgerPanelDomain.Panel;

public class PanelPhase
{
    public PanelPhase(PanelClass panel, Phase phase)
    {
        Panel = panel;
        Phase = phase;
    }
    public PanelPhase(PanelClass panel, Phase phase,DateTime startDate)
    {
        Panel = panel;
        Phase = phase;
        StartDate = startDate;
    }
    public PanelPhase()
    {
    }
    
    public PanelClass Panel { get; set; }
    public Phase Phase { get; set; }
    public DateTime? StartDate { get; set; } 
    public DateTime? EndDate { get; set; }
    public List<PhaseToDoItems> PhaseToDoItems { get; set; } = new();
    
    public bool UpdateRekrutingToDoItems(Recruitment.Recruitment recruitment)
    {
        if(Phase.PhaseType != PhaseType.Rekrutering)
            return false;
        
        var gemeenteTask = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Kies een gemeente voor je Panel"));
        if (gemeenteTask != null)
            gemeenteTask.IsFinished = !recruitment.Gemeente.IsNullOrEmpty();

        var lotingGroepenTask = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Maak je eerste vaste Loting groepen aan"));
        if (lotingGroepenTask != null)
            lotingGroepenTask.IsFinished = recruitment.DefaultQuestionsGroups.Count(p => p.isLotingGroup) > 0;

        var startLotingTask = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Start de 2de loting"));
        if (startLotingTask != null)
            startLotingTask.IsFinished = recruitment.DefaultQuestionsGroups.Any(q => q.Codes.Any());
        

        var beindigLotingTask = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Be eindig de 2de loting"));
        if (beindigLotingTask != null)
            beindigLotingTask.IsFinished = recruitment.IsFinished;
        
        return true;
    }
    
    public bool UpdateInforamtionProjectToDoItems(bool post,bool verslag, bool timeline)
    {
        if(Phase.PhaseType != PhaseType.InformatieProject)
            return false;
        
        var eerstePost = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Maak je eerste Posts"));
        if (eerstePost != null)
            eerstePost.IsFinished = post;
        
        var eersteVerlag = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Maak je eerste verslag"));
        if (eersteVerlag != null)
            eersteVerlag.IsFinished = verslag;
        
        var eersteTimeLineItem = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Voeg je eerste time line post toe"));
        if (eersteTimeLineItem != null)
            eersteTimeLineItem.IsFinished = timeline;
        
        
        return true;
    }
    public bool UpdateFaciliterenToDoItems(bool bijeenkomst,bool voting, bool resultaat)
    {
        if(Phase.PhaseType != PhaseType.Faciliteren)
            return false;
        
        var eersteFacilitatie = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Plan je eerste bij eenkomst"));
        if (eersteFacilitatie != null)
            eersteFacilitatie.IsFinished = bijeenkomst;
        
        var eersteVoting = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Hou je eerste voting"));
        if (eersteVoting != null)
            eersteVoting.IsFinished = voting;
        
        var eersteResultaten = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Publiceer de eerste resultaten van een voting"));
        if (eersteResultaten != null)
            eersteResultaten.IsFinished = resultaat;
        
        return true;
    }
    
    public bool UpdateReflecterenToDoItems(bool enqueteStart,bool enqueteVraag, bool published)
    {
        if(Phase.PhaseType != PhaseType.Reflecteren)
            return false;
        
        var eersteFacilitatie = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Maak je enquete aan"));
        if (eersteFacilitatie != null)
            eersteFacilitatie.IsFinished = enqueteStart;
        
        var eersteVoting = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Voeg je eerst enquete vragen toe"));
        if (eersteVoting != null)
            eersteVoting.IsFinished = enqueteVraag;
        
        var eersteResultaten = PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Stuur je enquete naar je Panel leden"));
        if (eersteResultaten != null)
            eersteResultaten.IsFinished = published;
        
        return true;
    }
}