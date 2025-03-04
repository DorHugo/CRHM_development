using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class Criteria
{
    public Criteria(Guid criteriaId, string name)
    {
        CriteriaId = criteriaId;
        Name = name;
    }

    public Criteria(string name)
    {
        CriteriaId = Guid.NewGuid();
        Name = name;
    }

    [Key] [Required] public Guid CriteriaId { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter the name of the criteria")]
    public string Name { get; set; }
}