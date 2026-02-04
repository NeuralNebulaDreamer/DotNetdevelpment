using LibrarySystem.Models;

namespace LibrarySystem.Interfaces;

public interface ILibraryServices
{
    void AddItem(LibraryItem  libraryItem);
    LibraryItem GetItem(string id);
    IEnumerable<LibraryItem> GetAllItems();
}