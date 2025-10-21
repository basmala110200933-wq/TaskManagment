using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TaskManagement
{
    public class UserTask : INotifyPropertyChanged
    {
        private UserViewModel _user;
        private TaskViewModel _tasks;

        public UserViewModel User
        {
            get => _user;
            set
            {
                _user = value;
                OnPropertyChanged();
            }
        }

        public TaskViewModel Tasks
        {
            get => _tasks;
            set
            {
                _tasks = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class UserViewModel : INotifyPropertyChanged 
    {
        private string _uName;

        public string UName
        {
            get => _uName;
            set
            {
                _uName = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class TaskViewModel : INotifyPropertyChanged 
    {
        private string _taskID;
        private string _titel;
        private string _tDescription;
        private string _tStatus;

        public string TaskID
        {
            get => _taskID;
            set
            {
                _taskID = value;
                OnPropertyChanged();
            }
        }

        public string Titel
        {
            get => _titel;
            set
            {
                _titel = value;
                OnPropertyChanged();
            }
        }

        public string TDescription
        {
            get => _tDescription;
            set
            {
                _tDescription = value;
                OnPropertyChanged();
            }
        }

        public string TStatus
        {
            get => _tStatus;
            set
            {
                _tStatus = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}