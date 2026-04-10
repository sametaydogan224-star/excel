using System;

namespace ITEnvanter.Domain
{
    public class EnvanterVarlik
    {
        public int Id { get; set; }
        public string VarlikTipi { get; set; } // Laptop, El Terminali, Monitör, vb.
        public string MarkaModel { get; set; }
        public string SeriNo { get; set; }
        public string DemirbasNo { get; set; }
        public VarlikDurumu Durum { get; set; }
        public DateTime? SatinAlimTarihi { get; set; }
        public string Aciklama { get; set; }
    }
}
