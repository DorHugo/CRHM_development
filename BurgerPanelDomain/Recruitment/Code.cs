using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Recruitment;

public class Code
{
    public Code(string selectedUserCode, Recruitment recruitment)
    {
        SelectedUserCode = selectedUserCode;
        Recruitment = recruitment;
    }

    [Key]
    [Required(AllowEmptyStrings = false)]
    public string SelectedUserCode { get; set; }

    [Required] public Recruitment Recruitment { get; set; }
}