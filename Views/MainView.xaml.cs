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

namespace Practice_ProjectManager.Views
{
    /// <summary>
    /// Interaction logic for MainView.xaml
    /// </summary>
    public partial class MainView : UserControl
    {
        private User _currentUser;
        public User CurrentUser { get; private set; }

        public MainView(User user)
        {
            InitializeComponent();
            CurrentUser = user;
            _currentUser = user;
            this.DataContext = new MainViewModel(user);
        }
        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.DataContext is MainViewModel vm)
            {
                vm.ProjectSelectedCommand.Execute(null);
            }
        }
            
        private void ContextMenu_Opened(object sender, RoutedEventArgs e)
        {
            if(sender is ContextMenu menu && menu.DataContext is TaskItem task)
            {
                if(DataContext is MainViewModel vm)
                {
                    bool isOwner = task.CreatedById == vm.CurrentUser.Id;

                    if (isOwner)
                    {
                        foreach (var item in menu.Items.OfType<MenuItem>())
                        {
                            item.Visibility = Visibility.Visible;
                            // item.Visibility = isOwner ? Visibility.Visible : Visibility.Collapsed;
                        }
                    }
                    else
                    {
                        MessageBox.Show("You are not authorized to change status of this task.");
                        return;
                    }
                }
            }
        }

        private void Task_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is ListBoxItem item && item.DataContext is TaskItem task)
            {
                if (DataContext is MainViewModel vm)
                {
                    var editWindow = new EditTaskWindow(task, vm.CurrentUser);
                    if (editWindow.ShowDialog() == true)
                    {
                        vm.LoadTasksForProject();
                    }
                }
            }
        }

        private void MoveToDo_Click(object sender, RoutedEventArgs e) => UpdateTaskStatus(sender, Models.TaskStatus.ToDo);
        private void MoveInProgress_Click(object sender, RoutedEventArgs e) => UpdateTaskStatus(sender, Models.TaskStatus.InProgress);
        private void MoveInReview_Click(object sender, RoutedEventArgs e) => UpdateTaskStatus(sender, Models.TaskStatus.InReview);
        private void MoveCompleted_Click(object sender, RoutedEventArgs e) => UpdateTaskStatus(sender, Models.TaskStatus.Completed);

        private void UpdateTaskStatus(object sender, Models.TaskStatus newStatus)
        {
            if (sender is MenuItem menuItem &&
                menuItem.DataContext is TaskItem task)
            {
                using var context = new AppDbContext();
                var taskInDb = context.Tasks.FirstOrDefault(t => t.Id == task.Id);
                if (taskInDb != null)
                {
                    taskInDb.Status = newStatus;
                    context.SaveChanges();
                }

                if (DataContext is MainViewModel vm)
                    vm.LoadTasksForProject();
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var loginView = new LoginView();
            Application.Current.MainWindow.Content = loginView;
        }

    }

}
