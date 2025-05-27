using System.ComponentModel.DataAnnotations;

namespace BurgerPanelDomain.Panel;

public class ToDoItems
{
    public ToDoItems(string taskText,bool isAutomatic)
    {
        TaskText = taskText;
        IsAutomatic = isAutomatic;
    }

    [Key]public Guid ToDoItemsId { get; set; }
    [StringLength(255)]
    public string TaskText { get; set; }
    public bool IsAutomatic { get; set; }
}