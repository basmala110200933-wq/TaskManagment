using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Data;
using TaskManagement.Model;

namespace TaskManagement
{
    public partial class UserManagement : Window
    {
        public EMPContext context = new EMPContext();

        public UserManagement()
        {
            InitializeComponent();
            LoadTaskData();
            dgUsers.SelectionChanged += DgUsers_SelectionChanged;
        }

        private void LoadTaskData()
        {
            try
            {
                var tasksWithUsers = context.Tasks
                    .Include(t => t.User) 
                    .ToList();

                var userTasks = tasksWithUsers.Select(t => new UserTask
                {
                    Tasks = new TaskViewModel
                    {
                        TaskID = t.TaskID.ToString(),
                        Titel = t.Title,
                        TDescription = t.TDescription,
                        TStatus = t.TStatus
                    },
                    User = new UserViewModel
                    {
                        UName = t.User.UName
                    }
                }).ToList();

                dgUsers.ItemsSource = userTasks;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        private void DgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgUsers.SelectedItem is UserTask selectedUserTask)
            {
                txtTaskId.Text = selectedUserTask.Tasks.TaskID;
                txtTitle.Text = selectedUserTask.Tasks.Titel;
                txtDescription.Text = selectedUserTask.Tasks.TDescription;
                txtEmployeeName.Text = selectedUserTask.User.UName;

                foreach (ComboBoxItem item in cmbStatus.Items)
                {
                    if (item.Content.ToString() == selectedUserTask.Tasks.TStatus)
                    {
                        cmbStatus.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void Button_click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtDescription.Text) || cmbStatus.SelectedItem == null || string.IsNullOrWhiteSpace(txtEmployeeName.Text))
                {
                    MessageBox.Show("Please fill in all fields (Title, Description, Status, Employee Name).");
                    return;
                }

                string newStatus = ((ComboBoxItem)cmbStatus.SelectedItem).Content.ToString();
                string employeeName = txtEmployeeName.Text;

                var employee = context.Users.FirstOrDefault(u => u.UName == employeeName);
                if (employee == null)
                {
                    MessageBox.Show("Employee not found. Please enter a valid employee name.");
                    return;
                }

                var newTask = new Tasks
                {
                    Title = txtTitle.Text,
                    TDescription = txtDescription.Text,
                    TStatus = newStatus,
                    usid = employee.UserID,
                    DueDate = DateTime.Now.AddDays(7) 
                };

                context.Tasks.Add(newTask);
                context.SaveChanges();
                MessageBox.Show("Task added successfully!");
                LoadTaskData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding task: {ex.Message}");
            }
        }

        private void Button1_click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtTaskId.Text, out int taskId))
                {
                    MessageBox.Show("Please select a Task ID to edit.");
                    return;
                }

                string employeeName = txtEmployeeName.Text;

                var taskToUpdate = context.Tasks
                    .Include(t => t.User) 
                    .FirstOrDefault(t => t.TaskID == taskId);

                if (taskToUpdate == null)
                {
                    MessageBox.Show("Task not found.");
                    return;
                }

                var newEmployee = context.Users.FirstOrDefault(u => u.UName == employeeName);
                if (newEmployee == null)
                {
                    MessageBox.Show("New Employee name not found in the database.");
                    return;
                }

                taskToUpdate.Title = txtTitle.Text;
                taskToUpdate.TDescription = txtDescription.Text;
                taskToUpdate.TStatus = ((ComboBoxItem)cmbStatus.SelectedItem).Content.ToString();
                taskToUpdate.usid = newEmployee.UserID; 

                context.SaveChanges();
                MessageBox.Show("Task updated successfully!");
                LoadTaskData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating task: {ex.Message}");
            }
        }

        private void Button2_click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(txtTaskId.Text, out int taskId))
                {
                    MessageBox.Show("Please select a Task ID to delete.");
                    return;
                }

                var taskToDelete = context.Tasks.FirstOrDefault(t => t.TaskID == taskId);

                if (taskToDelete == null)
                {
                    MessageBox.Show("Task not found.");
                    return;
                }

                if (MessageBox.Show($"Are you sure you want to delete Task ID: {taskId}?", "Confirm Delete", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    context.Tasks.Remove(taskToDelete);
                    context.SaveChanges();
                    MessageBox.Show("Task deleted successfully!");
                    LoadTaskData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting task: {ex.Message}");
            }
        }

        private void ClearFields()
        {
            txtTaskId.Clear();
            txtTitle.Clear();
            txtDescription.Clear();
            txtEmployeeName.Clear();
            cmbStatus.SelectedIndex = 0;
            dgUsers.SelectedItem = null;
        }
    }
}