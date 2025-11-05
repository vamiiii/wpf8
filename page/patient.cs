using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace WpfApp4.page
{
    public class AppointmentStory : INotifyPropertyChanged
    {
        private string _date;
        private int _doctor_id;
        private string _diagnosis;
        private string _recomendations;

        public string date
        {
            get => _date;
            set { _date = value; OnPropertyChanged(nameof(date)); }
        }

        public int doctor_id
        {
            get => _doctor_id;
            set { _doctor_id = value; OnPropertyChanged(nameof(doctor_id)); }
        }

        public string Diagnosis
        {
            get => _diagnosis;
            set { _diagnosis = value; OnPropertyChanged(nameof(Diagnosis)); }
        }

        public string Recomendations
        {
            get => _recomendations;
            set { _recomendations = value; OnPropertyChanged(nameof(Recomendations)); }
        }
        public string DoctorFullName { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class patient : INotifyPropertyChanged
    {
        private string _name;
        private string _lastName;
        private string _middleName;
        private string _birthday;
        private string _phoneNumber;
        private ObservableCollection<AppointmentStory> _appointmentStories;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(nameof(LastName)); }
        }

        public string MiddleName
        {
            get => _middleName;
            set { _middleName = value; OnPropertyChanged(nameof(MiddleName)); }
        }

        public string Birthday
        {
            get => _birthday;
            set { _birthday = value; OnPropertyChanged(nameof(Birthday)); }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set { _phoneNumber = value; OnPropertyChanged(nameof(PhoneNumber)); }
        }

        public ObservableCollection<AppointmentStory> AppointmentStories
        {
            get => _appointmentStories;
            set { _appointmentStories = value; OnPropertyChanged(nameof(AppointmentStories)); }
        }

        public string FullName => $"{LastName} {Name} {MiddleName}";

        public static ObservableCollection<patient> AllPatients { get; set; } = new ObservableCollection<patient>();

        public static ObservableCollection<patient> GetAllPatients()
        {
            return AllPatients;
        }

        public patient()
        {
            AppointmentStories = new ObservableCollection<AppointmentStory>();
        }

        public Func<int, string> GetDoctorFullNameFunc { get; set; }

        public void UpdateDoctorsFullNames(ObservableCollection<Doctor> doctors)
        {
            if (AppointmentStories != null)
            {
                foreach (var appointment in AppointmentStories)
                {
                    var doctor = doctors?.FirstOrDefault(d => d.Id == appointment.doctor_id);
                    appointment.DoctorFullName = doctor != null ? doctor.FullName : $"Доктор ID: {appointment.doctor_id}";
                }
            }
        }

        public void AddToAllPatients()
        {
            if (!AllPatients.Contains(this))
            {
                AllPatients.Add(this);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
