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
using TaskManagement.Data;
using TaskManagement.Model;

namespace TaskManagement
{
    /// <summary>
    /// Interaction logic for ViewTasks.xaml
    /// </summary>
        public partial class ViewTasks : Window
        {
            EMPContext context = new EMPContext();

            public ViewTasks()
            {
                InitializeComponent();
                LoadPageData();
            }

            private void LoadPageData()
            {
            try
            {
                var firstUser = context.Users.FirstOrDefault();
                if (firstUser != null)
                {
                    EmployeeName.Content = firstUser.UName;
                }

                var pendingTasks = context.Tasks.Where(t => t.TStatus == "Pending" || t.TStatus == "In Progress").ToList();
                dgTasks.ItemsSource = pendingTasks;
                var completedTasks = context.Tasks.Where(t => t.TStatus == "Completed").ToList();
                dgCompletedTasks.ItemsSource = completedTasks;
                dgTasks.SelectionChanged += (sender, e) =>
                {
                    if (dgTasks.SelectedItem is Tasks selectedTask)
                    {
                        TaskId.Text = selectedTask.TaskID.ToString();
                        foreach (ComboBoxItem item in combStatus.Items)
                        {
                            if (item.Content.ToString() == selectedTask.TStatus)
                            {
                                combStatus.SelectedItem = item;
                                break;
                            }
                        }
                    }
                };
                }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
            }

            private void Button_Click(object sender, RoutedEventArgs e)
            {
                try
                {
                    if (!int.TryParse(TaskId.Text, out int taskId))
                    {
                        MessageBox.Show("Please enter a valid Task ID number.");
                        return;
                    }

                    if (combStatus.SelectedItem == null)
                    {
                        MessageBox.Show("Please select a status.");
                        return;
                    }

                    var task = context.Tasks.FirstOrDefault(t => t.TaskID == taskId);
                    if (task == null)
                    {
                        MessageBox.Show("Task not found.");
                        return;
                    }
                    string newStatus = ((ComboBoxItem)combStatus.SelectedItem).Content.ToString();
                    task.TStatus = newStatus;
                    context.SaveChanges();
                    MessageBox.Show("Task status updated successfully!");
                    LoadPageData();

                    TaskId.Clear();
                    combStatus.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }
    }