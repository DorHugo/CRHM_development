using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BurgerPanelDomain.ContentManagement;

namespace BurgerPanelDomain.Panel;

public class Phase
{
    public Phase(Guid phaseId,PhaseType phaseType)
    {
        PhaseId = phaseId;
   
        PhaseType = phaseType;
        PhaseTasks = new List<ToDoItems>();
    }

    public Phase(PhaseType phaseType)
    {
        PhaseId = Guid.NewGuid();
        PhaseType = phaseType;
        PhaseTasks = new List<ToDoItems>();
    }

    public Phase()
    {
    }

    [Key] [Column(Order = 0)] [Required] public Guid PhaseId { get; set; }
    


    [Required] public PhaseType PhaseType { get; set; }
    public List<ToDoItems> PhaseTasks { get; set; }
    public List<PanelPhase> Panels { get; set; } = new List<PanelPhase>();
    
}