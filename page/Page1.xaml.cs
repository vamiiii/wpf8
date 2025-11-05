using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp4.page
{
    /// <summary>
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        public ObservableCollection<Doctor> Doctors { get; set; }
        public Doctor CurrentDoctor { get; set; } = new Doctor();

        public Page1(ObservableCollection<Doctor> doctors, Doctor doctorToEdit = null)
        {
            Doctors = doctors;
            if (doctorToEdit != null)
            {
                CurrentDoctor = doctorToEdit;
            }
            InitializeComponent();
            DataContext = this;
        }

        public Page1(ObservableCollection<Doctor> doctors) : this(doctors, null) { }

        private void RegButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(CurrentDoctor.LastName) ||
                string.IsNullOrEmpty(CurrentDoctor.FirstName) ||
                string.IsNullOrEmpty(CurrentDoctor.Specialization))
            {
                MessageBox.Show("Все поля обязательны для заполнения");
                return;
            }

            var passwordInput = regPassword.Password;
            var confirmPasswordInput = confirmPassword.Password;

            if (string.IsNullOrEmpty(passwordInput) || passwordInput.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов");
                return;
            }

            if (!Regex.IsMatch(passwordInput, @"^(?=.*[A-Za-z])(?=.*\d).{6,}$"))
            {
                MessageBox.Show("Пароль должен содержать буквы и цифры");
                return;
            }

            if (passwordInput != confirmPasswordInput)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            if (CurrentDoctor.Id == 0)
            {
                CurrentDoctor.Id = JSON.GenerateDoctorId();
                CurrentDoctor.Password = passwordInput;
                Doctors.Add(CurrentDoctor);

                JSON.SaveDoctorToFile(CurrentDoctor);

                MessageBox.Show($"Регистрация успешна! Ваш ID: {CurrentDoctor.Id}");
            }
            else
            {
                CurrentDoctor.Password = passwordInput;

                JSON.SaveDoctorToFile(CurrentDoctor);

                MessageBox.Show("Информация обновлена!");
            }

            NavigationService.GoBack();
        }

        private void ClearRegistrationForm(object sender, RoutedEventArgs e)
        {
            regPassword.Clear();
            confirmPassword.Clear();
            DataContext = null;
            DataContext = this;
            NavigationService.GoBack();
        }
    }
}
