namespace LibrarySystem.Models;

public abstract class LibraryItem
{
    public string id { get; init; } // init means it only be set during creation
    public string title { get; init; }
    public bool IsCheckOut { get; set; }
    protected LibraryItem(string id, string title) => (id, title) = (id, title);  
    public abstract void DisplayDetails();

}

