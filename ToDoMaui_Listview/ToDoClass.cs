namespace ToDoMaui_Listview;

using System.ComponentModel;
using System.Runtime.CompilerServices;

public class ToDoClass : INotifyPropertyChanged
{
    public ToDoClass() { }

    int _id;
    string _title = string.Empty;
    string _detail = string.Empty;

    public int id
    {
        get => _id;
        set { _id = value; OnPropertyChanged(nameof(id)); }
    }

    public string title
    {
        get => _title;
        set { _title = value; OnPropertyChanged(nameof(title)); }
    }

    public string detail
    {
        get => _detail;
        set { _detail = value; OnPropertyChanged(nameof(detail)); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    protected bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}