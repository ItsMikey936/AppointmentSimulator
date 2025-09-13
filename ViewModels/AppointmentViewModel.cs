using AppointmentSimulator.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace AppointmentSimulator.ViewModels
{
    public class AppointmentViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private string name;
        public string Name { get => name; set { name = value; OnPropertyChanged(); } }

        private string subject;
        public string Subject { get => subject; set { subject = value; OnPropertyChanged(); } }

        private DateTime appointmentDate = DateTime.Today;
        public DateTime AppointmentDate { get => appointmentDate; set { appointmentDate = value; OnPropertyChanged(); } }

        private TimeSpan startingTime;
        public TimeSpan StartingTime { get => startingTime; set { startingTime = value; OnPropertyChanged(); } }

        private TimeSpan endingTime;
        public TimeSpan EndingTime { get => endingTime; set { endingTime = value; OnPropertyChanged(); } }

        private Appointment selectedAppointment;
        public Appointment SelectedAppointment { get => selectedAppointment; set { selectedAppointment = value; OnPropertyChanged(); } }

        public ObservableCollection<Appointment> Appointments { get; set; } = GlobalData.Appointments;

        public ICommand AddAppointmentCommand { get; }
        public ICommand DeleteAppointmentCommand { get; }

        public AppointmentViewModel()
        {
            AddAppointmentCommand = new Command(AddAppointment);
            DeleteAppointmentCommand = new Command(DeleteAppointment);
        }

        void AddAppointment()
        {
            if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Subject))
            {
                ShowAlert("Todos los campos son obligatorios.");
                return;
            }

            var start = AppointmentDate.Date + StartingTime;
            var end = AppointmentDate.Date + EndingTime;

            if (start >= end)
            {
                ShowAlert("La hora de inicio debe ser menor que la hora de término.");
                return;
            }

            if (start < DateTime.Now)
            {
                ShowAlert("La fecha y hora deben ser en el futuro.");
                return;
            }

            if (Appointments.Any(a =>
                a.AppointmentDate.Date == AppointmentDate.Date &&
                ((start >= a.StartingDate && start < a.EndingDate) ||
                 (end > a.StartingDate && end <= a.EndingDate) ||
                 (start <= a.StartingDate && end >= a.EndingDate))))
            {
                ShowAlert("La cita se traslapa con otra existente.");
                return;
            }

            var newAppointment = new Appointment
            {
                Name = Name,
                Subject = Subject,
                AppointmentDate = AppointmentDate,
                StartingTime = StartingTime,
                EndingTime = EndingTime
            };

            Appointments.Add(newAppointment);
            ClearFields();
        }

        void DeleteAppointment()
        {
            if (SelectedAppointment != null)
                Appointments.Remove(SelectedAppointment);
        }

        void ShowAlert(string message) =>
            Application.Current.MainPage?.DisplayAlert("Error", message, "OK");

        void ClearFields()
        {
            Name = string.Empty;
            Subject = string.Empty;
            StartingTime = TimeSpan.Zero;
            EndingTime = TimeSpan.Zero;
        }
    }
}
