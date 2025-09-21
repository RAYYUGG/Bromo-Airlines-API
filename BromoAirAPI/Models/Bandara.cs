namespace BromoAirAPI.Models
{
    public class Bandara
    {
        public int Id { get; set; }
        public string Nama { get; set; }
        public string KodeIATA { get; set; }
        public string Kota { get; set; }
        public int NegaraID { get; set; }
        public int JumlahTerminal { get; set; }
        public string Alamat { get; set; }
        public ICollection<JadwalPenerbangan> jadwalPenerbangan { get; set; }
    }
}
