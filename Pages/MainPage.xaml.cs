using AppointmentSimulator.Models;
using AppointmentSimulator.ViewModels;

namespace AppointmentSimulator.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            BindingContext = new AppointmentViewModel(); 
        }

        private async void OnAddAppointmentClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddNewAppointmentPage());
        }
    }
}
