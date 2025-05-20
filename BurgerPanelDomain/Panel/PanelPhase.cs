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

        PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Kies een gemeente voor je Panel")).IsFinished = !recruitment.Gemeente.IsNullOrEmpty();
        PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Maak je eerste vaste Loting groepen aan")).IsFinished = recruitment.DefaultQuestionsGroups.Count(p => p.isLotingGroup) > 0;
        PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Start de 2de loting")).IsFinished =
            recruitment.DefaultQuestionsGroups.Any(q => q.Codes.Any());
        PhaseToDoItems.SingleOrDefault(p => p.ToDoItems.TaskText.Equals("Be eindig de 2de loting")).IsFinished = false;
        
        
        return true;
    }
}