namespace BurgerPanelUI_MVC.Models.Dto;

public class LotingDto
{
    public string Name { get; set; }
    public string LotingId { get; set; }
    public int AantalNietAangemeld { get; set; }
    public int AantalDeelnemers { get; set; }
    public int AantalAfgewezen { get; set; }
}