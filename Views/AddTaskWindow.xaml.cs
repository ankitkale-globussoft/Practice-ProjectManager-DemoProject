using Practice_ProjectManager.Data;
using Practice_ProjectManager.Models;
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

namespace Practice_ProjectManager.Views
{
    /// <summary>
    /// Interaction logic for AddTaskWindow.xaml
    /// </summary>
    public partial class AddTaskWindow : Window
    {
        public TaskItem CreatedTask { get; private set; }
        private readonly Project _project;
        private readonly User _currentUser;

        public AddTaskWindow(Project project, User currentUser)
        {
            InitializeComponent();
            _project = project;
            _currentUser = currentUser;
            LoadDevelopers();

        }

        private void LoadDevelopers()
        {
            using var context = new AppDbContext();

            var developers = context.Users
                .Where(u => u.Role == "Developer")
                .Select(u => u.Username)
                .ToList();

            AssignedToBox.ItemsSource = developers;
        }


        private void AddTask_Click(object sender, RoutedEventArgs e)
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

            PriorityLevel priority = PriorityLevel.Medium;

            if (PriorityBox.SelectedItem is ComboBoxItem selectedItem)
            {
                string priorityText = selectedItem.Content.ToString().Replace(" ", "");

                switch (priorityText)
                {
                    case "VeryHigh":
                        priority = PriorityLevel.VeryHigh;
                        break;
                    case "High":
                        priority = PriorityLevel.High;
                        break;
                    case "Medium":
                        priority = PriorityLevel.Medium;
                        break;
                    case "Least":
                        priority = PriorityLevel.Least;
                        break;
                    case "VeryLeast":
                        priority = PriorityLevel.VeryLeast;
                        break;
                    default:
                        priority = PriorityLevel.Medium;
                        break;
                }
            }

            CreatedTask = new TaskItem
            {
                Title = TitleBox.Text,
                AssignedTo = AssignedToBox.SelectedItem?.ToString(),
                Priority = priority,
                StartDate = StartDatePicker.SelectedDate ?? DateTime.Today,
                DueDate = DueDatePicker.SelectedDate ?? DateTime.Today.AddDays(7),
                Description = DescriptionBox.Text,
                Status = Models.TaskStatus.ToDo,
                ProjectId = _project.Id,
                CreatedById = _currentUser.Id
            };

            this.DialogResult = true;
        }

    }
}
