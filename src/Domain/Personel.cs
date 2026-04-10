using System;

namespace ITEnvanter.Domain
{
    public class Personel
    {
        public int Id { get; set; }
        public string SicilNo { get; set; }
        public string AdSoyad { get; set; }
        public string Departman { get; set; }
        public string Unvan { get; set; }
        public string Eposta { get; set; }
        public bool AktifMi { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
    }
}
