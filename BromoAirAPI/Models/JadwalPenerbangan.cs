namespace BromoAirAPI.Models
{
    public class JadwalPenerbangan
    {
        public int ID { get; set; }
        public string KodePenerbangan { get; set; }
        public int BandaraKeberangkatanID { get; set; } 
        public int BandaraTujuanID { get; set; }
        public int MaskapaiID { get; set; } 
        public DateTime TanggalWaktuKeberangkatan { get; set; } 
        public int DurasiPenerbangan { get; set; }
        public double HargaPerTiket { get; set; }

        public Bandara BandaraKebarangkatan { get; set; }
    }
}
