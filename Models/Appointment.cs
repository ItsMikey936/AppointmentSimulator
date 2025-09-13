namespace AppointmentSimulator.Models
{
    public class Appointment
    {
        public string Name { get; set; }
        public string Subject { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan StartingTime { get; set; }
        public TimeSpan EndingTime { get; set; }

        public DateTime StartingDate => AppointmentDate.Date + StartingTime;
        public DateTime EndingDate => AppointmentDate.Date + EndingTime;
    }
}
