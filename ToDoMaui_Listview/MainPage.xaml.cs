using System.Collections.ObjectModel;

namespace ToDoMaui_Listview;

public partial class MainPage : ContentPage
{
    private ObservableCollection<ToDoClass> todoList = new ObservableCollection<ToDoClass>();
    private ToDoClass? selectedItem = null;
    private int nextId = 1;

    public MainPage()
    {
        InitializeComponent();
        todoLV.ItemsSource = todoList;
    }

    private void AddToDoItem(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(titleEntry.Text))
        {
            DisplayAlert("Missing Title", "Please enter a task title.", "OK");
            return;
        }

        var newItem = new ToDoClass
        {
            id = nextId++,
            title = titleEntry.Text.Trim(),
            detail = detailsEditor.Text?.Trim() ?? string.Empty
        };

        todoList.Add(newItem);
        ClearInputs();
    }

    private void todoLV_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        if (e.Item is ToDoClass item)
        {
            selectedItem = item;
            titleEntry.Text = item.title;
            detailsEditor.Text = item.detail;

            addBtnBorder.IsVisible = false;
            editBtnBorder.IsVisible = true;
            cancelBtnBorder.IsVisible = true;

            todoLV.SelectedItem = null;
        }
    }

    private void TodoLV_OnItemSelected(object sender, SelectedItemChangedEventArgs e) { }

    private void EditToDoItem(object sender, EventArgs e)
    {
        if (selectedItem == null) return;

        if (string.IsNullOrWhiteSpace(titleEntry.Text))
        {
            DisplayAlert("Missing Title", "Please enter a task title.", "OK");
            return;
        }

        selectedItem.title = titleEntry.Text.Trim();
        selectedItem.detail = detailsEditor.Text?.Trim() ?? string.Empty;

        var idx = todoList.IndexOf(selectedItem);
        todoList.RemoveAt(idx);
        todoList.Insert(idx, selectedItem);

        CancelEdit(sender, e);
    }

    private void CancelEdit(object sender, EventArgs e)
    {
        selectedItem = null;
        ClearInputs();

        addBtnBorder.IsVisible = true;
        editBtnBorder.IsVisible = false;
        cancelBtnBorder.IsVisible = false;
    }

    private async void DeleteToDoItem(object sender, EventArgs e)
    {
        if (sender is Button btn && int.TryParse(btn.ClassId, out int id))
        {
            var item = todoList.FirstOrDefault(t => t.id == id);
            if (item == null) return;

            bool confirm = await DisplayAlert(
                "Delete Task",
                $"Delete \"{item.title}\"?",
                "Delete", "Cancel");

            if (confirm)
            {
                todoList.Remove(item);
                if (selectedItem?.id == id)
                    CancelEdit(sender, e);
            }
        }
    }

    private void ClearInputs()
    {
        titleEntry.Text = string.Empty;
        detailsEditor.Text = string.Empty;
    }
}