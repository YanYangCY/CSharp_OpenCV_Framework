using CSharp_OpenCV_Framework.Model;
using GalaSoft.MvvmLight;
using GalaSoft.MvvmLight.Command;
using System.Collections.ObjectModel;

namespace CSharp_OpenCV_Framework.ViewModel
{
    /// <summary>
    /// This class contains properties that the main View can data bind to.
    /// <para>
    /// Use the <strong>mvvminpc</strong> snippet to add bindable properties to this ViewModel.
    /// </para>
    /// <para>
    /// You can also use Blend to data bind with the tool's support.
    /// </para>
    /// <para>
    /// See http://www.galasoft.ch/mvvm
    /// </para>
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        /// <summary>
        /// Initializes a new instance of the MainViewModel class.
        /// </summary>
        public MainViewModel()
        {
            ////if (IsInDesignMode)
            ////{
            ////    // Code runs in Blend --> create design time data.
            ////}
            ////else
            ////{
            ////    // Code runs "for real"
            ////}
        }

        private string _newTitle;
        public string NewTitle
        {
            get => _newTitle;
            set { _newTitle = value; RaisePropertyChanged(); }
        }

        public ObservableCollection<Todo> Items { get; } = new ObservableCollection<Todo>();

        // ÃüÁî
        private RelayCommand _addCommand;
        public RelayCommand AddCommand =>
            _addCommand ?? (_addCommand = new RelayCommand(() =>
            {
                if (string.IsNullOrWhiteSpace(NewTitle)) return;
                Items.Add(new Todo { Title = NewTitle });
                NewTitle = string.Empty;
            }));

        private RelayCommand<Todo> _removeCommand;
        public RelayCommand<Todo> RemoveCommand =>
            _removeCommand ?? (_removeCommand = new RelayCommand<Todo>(item =>
            {
                if (item != null) Items.Remove(item);
            }));
    }
}