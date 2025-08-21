using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Practice_ProjectManager.Data;
using Practice_ProjectManager.Models;
using Practice_ProjectManager.Services;
using Practice_ProjectManager.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;


namespace Practice_ProjectManager.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly ProjectService _projectService;

        [ObservableProperty]
        private ObservableCollection<Project> projects;

        [ObservableProperty]
        private Project selectedProject;

        [ObservableProperty]
        private ObservableCollection<TaskItem> toDoTasks;

        [ObservableProperty]
        private ObservableCollection<TaskItem> inProgressTasks;

        [ObservableProperty]
        private ObservableCollection<TaskItem> inReviewTasks;

        [ObservableProperty]
        private ObservableCollection<TaskItem> completedTasks;

        public User CurrentUser { get; set; }

        public string Username => CurrentUser?.Username ?? "User";
        public string UserRole => CurrentUser?.Role ?? "Null Role";

        public MainViewModel(User user)
        {
            _projectService = new ProjectService(new Data.AppDbContext());
            CurrentUser = user;
            LoadProjects();
        }

        [RelayCommand]
        private void AddProject()
        {
            var projectName = Microsoft.VisualBasic.Interaction.InputBox("Enter Project Name:", "Add Project");

            if (!string.IsNullOrWhiteSpace(projectName))
            {
                _projectService.AddProject(projectName);
                LoadProjects();
            }
        }
        
        [RelayCommand]
        private void ProjectSelected()
        {
            if (SelectedProject != null)
                LoadTasksForProject();
                LoadPriorityChartData();
                LoadLatestComments();
        }

        private void LoadProjects()
        {
            Projects = new ObservableCollection<Project>(_projectService.GetAllProjects());

            if (Projects.Any())
            {
                SelectedProject = Projects.First();
                LoadTasksForProject();
                LoadLatestComments();
                LoadPriorityChartData();
            }
        }

        [RelayCommand]
        private void AddTask()
        {
            if (SelectedProject == null) return;

            var taskWindow = new AddTaskWindow(SelectedProject, CurrentUser); 
            if (taskWindow.ShowDialog() == true)
            {
                var newTask = taskWindow.CreatedTask;

                using var context = new AppDbContext();
                context.Tasks.Add(newTask);
                context.SaveChanges();

                LoadTasksForProject();
                LoadPriorityChartData();
            }
        }

        public ISeries[] TaskStatusSeries { get; set; }
        public string[] TaskStatusLabels { get; set; }

        public void LoadTasksForProject()
        {
            if (SelectedProject == null) return;

            using var context = new AppDbContext();

            var projectWithTasks = context.Projects
                .Include(p => p.Tasks)
                .FirstOrDefault(p => p.Id == SelectedProject.Id);

            var tasks = projectWithTasks?.Tasks ?? new List<TaskItem>();

            ToDoTasks = new ObservableCollection<TaskItem>(tasks.Where(t => t.Status == Models.TaskStatus.ToDo));
            InProgressTasks = new ObservableCollection<TaskItem>(tasks.Where(t => t.Status == Models.TaskStatus.InProgress));
            InReviewTasks = new ObservableCollection<TaskItem>(tasks.Where(t => t.Status == Models.TaskStatus.InReview));
            CompletedTasks = new ObservableCollection<TaskItem>(tasks.Where(t => t.Status == Models.TaskStatus.Completed));

            // chart setup here
            TaskStatusSeries = new ISeries[]
             {
                new PieSeries<int> { Values = [ToDoTasks.Count], Name = "To-Do", Fill = new SolidColorPaint(SKColors.LightBlue) },
                new PieSeries<int> { Values = [InProgressTasks.Count], Name = "In Progress", Fill = new SolidColorPaint(SKColors.Orange) },
                new PieSeries<int> { Values = [InReviewTasks.Count], Name = "In Review", Fill = new SolidColorPaint(SKColors.MediumPurple) },
                new PieSeries<int> { Values = [CompletedTasks.Count], Name = "Completed", Fill = new SolidColorPaint(SKColors.LightGreen) },
            };
            TaskStatusLabels = new[] { "To-Do", "In Progress", "In Review", "Completed" };

            OnPropertyChanged(nameof(TaskStatusSeries));
            OnPropertyChanged(nameof(TaskStatusLabels));
        }

        public ISeries[] PrioritySeries { get; set; }
        public Axis[] XAxes { get; set; }
        public Axis[] YAxes { get; set; }

        private void LoadPriorityChartData()
        {
            using var context = new AppDbContext();
            var priorities = Enum.GetValues(typeof(PriorityLevel)).Cast<PriorityLevel>().ToList();
            var counts = priorities.Select(p => context.Tasks.Where(t => t.ProjectId == SelectedProject.Id).Count(t => (int)t.Priority == (int)p)).ToList();

            PrioritySeries = new ISeries[]
            {
                new ColumnSeries<int>
                {
                    Values = counts,
                    Name = "Tasks by Priority"
                }
            };

            XAxes = new Axis[]
            {
                new Axis
                {
                    Labels = priorities.Select(p => p.ToString()).ToArray(),
                    LabelsRotation = 15
                }
            };

            YAxes = new Axis[]
            {
                new Axis
                {
                    Name = "count",
                    MinLimit = 0
                }
            };

            OnPropertyChanged(nameof(PrioritySeries));
            OnPropertyChanged(nameof(XAxes));
            OnPropertyChanged(nameof(YAxes));

        }

        public ObservableCollection<CommentViewModel> LatestComments { get; set; } = new();
        private void LoadLatestComments()
        {
            using var context = new AppDbContext();
            var comments = context.Comments.Include(c => c.TaskItem).Where(c => c.TaskItem.ProjectId == SelectedProject.Id)
                .OrderByDescending(c => c.Timestamp).Take(10)
                .Select(c => new CommentViewModel
                {
                    Username = c.UserName,
                    Message = c.Message,
                    Timestamp = c.Timestamp,
                    TaskTitle = c.TaskItem.Title
                }).ToList();
            LatestComments = new ObservableCollection<CommentViewModel>(comments);
            OnPropertyChanged(nameof(LatestComments));
        }

    }
}
