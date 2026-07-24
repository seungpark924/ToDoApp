using TodoApi.Models;

namespace TodoApi.Services;

public class TodoRepository
{
    private readonly List<TodoItem> _items = new();

    private int _idCounter = 1;

    public IEnumerable<TodoItem> GetAll() => _items;

    public TodoItem Add(string title)
    {
        var item = new TodoItem
        {
            Id = _idCounter++,
            Title = title,
            IsComplete = false
        };
        _items.Add(item);
        return item;
    }

    public TodoItem? Update(int id, bool isComplete)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item == null) return null;

        item.IsComplete = isComplete;
        return item;
    }

    public bool Delete(int id)
    {
        var item = _items.FirstOrDefault(x => x.Id == id);
        if (item == null) return false;

        _items.Remove(item);
        return true;
    }
}