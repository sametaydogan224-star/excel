namespace ITEnvanter.Domain
{
    public class ErisimBilgisi
    {
        public int Id { get; set; }
        public int PersonelId { get; set; }
        public string UzakMasaustuKullaniciAdi { get; set; }
        public string UzakMasaustuSifreSifreli { get; set; }
        public string EpostaAdresi { get; set; }
        public string EpostaSifreSifreli { get; set; }
    }
}
