using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Storage;
using TaskManager.Models;

namespace TaskManager.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private const string StorageKey = "TaskList";

        public ObservableCollection<TaskItem> Tasks { get; }
            = new ObservableCollection<TaskItem>();

        [ObservableProperty]
        private string newTaskTitle = string.Empty;

        public MainViewModel()
        {
            LoadTasks();

            Tasks.CollectionChanged += OnTasksCollectionChanged;
        }

        // Добавление задачи
        [RelayCommand(CanExecute = nameof(CanAddTask))]
        private void AddTask()
        {
            if (string.IsNullOrWhiteSpace(NewTaskTitle))
                return;

            Tasks.Add(new TaskItem
            {
                Title = NewTaskTitle.Trim(),
                IsCompleted = false
            });

            NewTaskTitle = string.Empty;
        }

        private bool CanAddTask()
        {
            return !string.IsNullOrWhiteSpace(NewTaskTitle);
        }

        partial void OnNewTaskTitleChanged(string value)
        {
            AddTaskCommand.NotifyCanExecuteChanged();
        }

        // Удаление задачи
        [RelayCommand]
        private void DeleteTask(TaskItem task)
        {
            if (task != null)
                Tasks.Remove(task);
        }

        // Отслеживание изменений коллекции
        private void OnTasksCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.OldItems != null)
            {
                foreach (TaskItem task in e.OldItems)
                    task.PropertyChanged -= OnTaskPropertyChanged;
            }

            if (e.NewItems != null)
            {
                foreach (TaskItem task in e.NewItems)
                    task.PropertyChanged += OnTaskPropertyChanged;
            }

            SaveTasks();
        }

        // Отслеживание изменения статуса задачи
        private void OnTaskPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            SaveTasks();
        }

        // Сохранение списка
        private void SaveTasks()
        {
            string json = JsonSerializer.Serialize(Tasks.ToList());

            Preferences.Default.Set(StorageKey, json);
        }

        // Загрузка списка
        private void LoadTasks()
        {
            string json = Preferences.Default.Get(
                StorageKey, string.Empty);

            if (string.IsNullOrWhiteSpace(json))
                return;

            try
            {
                var savedTasks =
                    JsonSerializer.Deserialize<List<TaskItem>>(json);

                if (savedTasks == null)
                    return;

                foreach (var task in savedTasks)
                {
                    task.PropertyChanged += OnTaskPropertyChanged;
                    Tasks.Add(task);
                }
            }
            catch (JsonException)
            {
                Tasks.Clear();
            }
        }
    }
}
