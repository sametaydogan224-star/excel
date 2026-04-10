using System.Collections.Generic;
using ITEnvanter.Domain;

namespace ITEnvanter.Services
{
    public interface IEnvanterServisi
    {
        void YeniVarlikEkle(EnvanterVarlik varlik);
        void PersoneleZimmetle(int personelId, int varlikId, string islemYapanKullanici);
        void ZimmetIadeAl(int personelId, int varlikId, string islemYapanKullanici);
        IReadOnlyList<EnvanterVarlik> StoktakiVarliklariGetir();
        IReadOnlyList<ZimmetKaydi> PersonelGecmisiniGetir(int personelId);
    }
}
