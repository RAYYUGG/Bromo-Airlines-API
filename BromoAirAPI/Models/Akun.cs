namespace BromoAirAPI.Models
{
    public class Akun
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Nama { get; set; }
        public DateOnly TanggalLahir { get; set; }
        public string NomorTelepon { get; set; }
        public bool MerupakanAdmin { get; set; }
    }
}
