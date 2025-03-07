using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BurgerPanelDomain.ContentManagement;

namespace BurgerPanelDomain.Panel;

public class Phase
{
    [Key, Column(Order = 0)]
    [Required]
    public Guid PhaseId { get; set; }
    [Required(AllowEmptyStrings = false)]
    public string PhaseName { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    [Required]
    public PhaseType PhaseType { get; set; }
    public List<Document> Documents { get; set; }

    public Phase(Guid phaseId, string phaseName, DateTime startDate, DateTime endDate, PhaseType phaseType)
    {
        PhaseId = phaseId;
        PhaseName = phaseName;
        StartDate = startDate;
        EndDate = endDate;
        PhaseType = phaseType;
        Documents = new List<Document>();
    }

    public Phase(string phaseName, PhaseType phaseType)
    {
        PhaseId = Guid.NewGuid();
        PhaseName = phaseName;
        PhaseType = phaseType;
        Documents = new List<Document>();
    }
}