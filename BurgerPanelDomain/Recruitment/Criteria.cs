using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class Criteria
{
    public Criteria(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public Criteria(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }

    [Key] [Required] public Guid Id { get; set; }

    [Required(AllowEmptyStrings = false, ErrorMessage = "Please enter the name of the criteria")]
    public string Name { get; set; }
}