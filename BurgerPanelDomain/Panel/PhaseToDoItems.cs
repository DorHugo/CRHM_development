namespace BurgerPanelDomain.Panel;

public class PhaseToDoItems
{
    public PhaseToDoItems( PanelPhase panelPhase, ToDoItems toDoItems)
    {
        IsFinished = false;
        ToDoItems = toDoItems;
        PanelPhase = panelPhase;
    }

    public PhaseToDoItems()
    {
    }

    public bool IsFinished { get; set; }
    public PanelPhase PanelPhase  { get; set; }
    public ToDoItems ToDoItems { get; set; }
}