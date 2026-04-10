using System;

namespace ITEnvanter.Domain
{
    public class ZimmetKaydi
    {
        public int Id { get; set; }
        public int PersonelId { get; set; }
        public int EnvanterVarlikId { get; set; }
        public ZimmetIslemTipi IslemTipi { get; set; }
        public DateTime IslemTarihi { get; set; }
        public string IslemYapanKullanici { get; set; }
        public string Notlar { get; set; }
    }
}
