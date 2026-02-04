namespace LibrarySystem.Services;
using LibrarySystem.Interfaces;
using LibrarySystem.Models;
using System.Linq;

public class LibraryServices : ILibraryServices
{
    private readonly List<LibraryItem> _items = new();
    void AddItem(LibraryItem item) => _item.Add(item);

    //using linq for professional search
    public LibraryItem? FindItemById(string id) => _items.FirstOrDefault(i => i.id == id);

    public IEnumerable<LibraryItem> GetAllitems() => _items;
}

