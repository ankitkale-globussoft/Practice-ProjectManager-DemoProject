using Practice_ProjectManager.Data;
using Practice_ProjectManager.Models;
using Practice_ProjectManager.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;

namespace Practice_ProjectManager.Views
{
    /// <summary>
    /// Interaction logic for EditTaskWindow.xaml
    /// </summary>
    public partial class EditTaskWindow : Window
    {
        private readonly TaskItem _task;
        private readonly User _currentUser;
        private MainViewModel _viewModel;
        private bool _isCreator;


        public EditTaskWindow(TaskItem task, User currentUser)
        {
            InitializeComponent();
            _task = task;
            _currentUser = currentUser;
            _isCreator = currentUser.Id == _task.CreatedById;

            LoadTaskDetails();
            LoadDevelopers();
            LoadComments();
        }

        private void LoadTaskDetails()
        {
            using var context = new AppDbContext();

            TitleBox.Text = _task.Title;
            CreatorName.Text = $"CreatedBy: {(context.Users.FirstOrDefault(u => u.Id == _task.CreatedById)).Username}";
            StartDatePicker.SelectedDate = _task.StartDate;
            DueDatePicker.SelectedDate = _task.DueDate;
            DescriptionBox.Text = _task.Description;
            PriorityBox.Text = _task.Priority.ToString();

            if (!_isCreator)
            {
                TitleBox.IsReadOnly = true;
                StartDatePicker.IsEnabled = false;
                DueDatePicker.IsEnabled = false;
                DescriptionBox.IsReadOnly = true;
                PriorityBox.IsEnabled = false;
                AssignedToBox.IsEnabled = false;

                SaveButton.Visibility = Visibility.Collapsed;
                DeleteButton.Visibility = Visibility.Collapsed;

                // Optional: Show a message
                // NotCreatorMessage.Visibility = Visibility.Visible;
            }
        }

        private void LoadDevelopers()
        {
            using var context = new AppDbContext();

            var developers = context.Users
                .Where(u => u.Role == "Developer")
                .Select(u => u.Username)
                .ToList();

            AssignedToBox.ItemsSource = developers;
            AssignedToBox.SelectedItem = _task.AssignedTo;
        }

        private void LoadComments()
        {
            using var context = new AppDbContext();

            var comments = context.Comments
                .Where(c => c.TaskItemId == _task.Id)
                .OrderByDescending(c => c.Timestamp)
                .ToList();

            CommentsListBox.ItemsSource = comments;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using var context = new AppDbContext();

            var existingTask = context.Tasks.FirstOrDefault(t => t.Id == _task.Id);
            if (existingTask != null)
            {
                TitleError.Text = "";
                AssignedToError.Text = "";
                PriorityError.Text = "";
                StartDateError.Text = "";
                DueDateError.Text = "";
                DescriptionError.Text = "";

                bool isValid = true;

                if (string.IsNullOrWhiteSpace(TitleBox.Text))
                {
                    TitleError.Text = "Title is required.";
                    isValid = false;
                }

                if (AssignedToBox.SelectedItem == null)
                {
                    AssignedToError.Text = "Please select a user.";
                    isValid = false;
                }

                if (PriorityBox.SelectedItem == null)
                {
                    PriorityError.Text = "Please select priority.";
                    isValid = false;
                }

                if (StartDatePicker.SelectedDate == null)
                {
                    StartDateError.Text = "Start date is required.";
                    isValid = false;
                }

                if (DueDatePicker.SelectedDate == null)
                {
                    DueDateError.Text = "Due date is required.";
                    isValid = false;
                }
                else if (StartDatePicker.SelectedDate != null && DueDatePicker.SelectedDate < StartDatePicker.SelectedDate)
                {
                    DueDateError.Text = "Due date cannot be earlier than start date.";
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(DescriptionBox.Text))
                {
                    DescriptionError.Text = "Please enter description.";
                    isValid = false;
                }

                if (!isValid)
                    return;

                existingTask.Title = TitleBox.Text;
                existingTask.AssignedTo = AssignedToBox.SelectedItem?.ToString();

                string priorityText = PriorityBox.Text.Replace(" ", "");
                existingTask.Priority = Enum.Parse<PriorityLevel>(priorityText);

                existingTask.StartDate = StartDatePicker.SelectedDate ?? DateTime.Today;
                existingTask.DueDate = DueDatePicker.SelectedDate ?? DateTime.Today.AddDays(7);
                existingTask.Description = DescriptionBox.Text;

                context.SaveChanges();
            }

            this.DialogResult = true;
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!_isCreator)
            {
                MessageBox.Show("You are not authorized to delete this task.");
                return;
            }

            var result = MessageBox.Show("Are you sure you want to delete this task?", "Confirm Delete", MessageBoxButton.YesNo);
            if (result == MessageBoxResult.Yes)
            {
                using var context = new AppDbContext();
                var taskToDelete = context.Tasks.FirstOrDefault(t => t.Id == _task.Id);
                if (taskToDelete != null)
                {
                    context.Tasks.Remove(taskToDelete);
                    context.SaveChanges();
                    this.DialogResult = true;
                }
            }
        }   

        private void AddComment_Click(object sender, RoutedEventArgs e)
        {
            var message = NewCommentBox.Text.Trim();
            if (string.IsNullOrEmpty(message)) return;

            using var context = new AppDbContext();

            var comment = new Comment
            {
                TaskItemId = _task.Id,
                UserName = _currentUser.Username,
                Message = message,
                Timestamp = DateTime.Now
            };

            context.Comments.Add(comment);
            context.SaveChanges();

            NewCommentBox.Text = "";
            LoadComments();
        }
    }
}
