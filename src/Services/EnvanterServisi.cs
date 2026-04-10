using System;
using System.Collections.Generic;
using System.Linq;
using ITEnvanter.Domain;

namespace ITEnvanter.Services
{
    // Demo amaçlı bellek içi servis.
    // Gerçek projede EF DbContext ile repository üzerinden çalıştırılmalıdır.
    public class EnvanterServisi : IEnvanterServisi
    {
        private readonly List<EnvanterVarlik> _varliklar = new List<EnvanterVarlik>();
        private readonly List<ZimmetKaydi> _zimmetler = new List<ZimmetKaydi>();

        public void YeniVarlikEkle(EnvanterVarlik varlik)
        {
            if (varlik == null) throw new ArgumentNullException(nameof(varlik));
            if (string.IsNullOrWhiteSpace(varlik.SeriNo)) throw new ArgumentException("Seri no zorunludur.");

            varlik.Durum = VarlikDurumu.Stokta;
            _varliklar.Add(varlik);
        }

        public void PersoneleZimmetle(int personelId, int varlikId, string islemYapanKullanici)
        {
            var varlik = _varliklar.SingleOrDefault(x => x.Id == varlikId);
            if (varlik == null) throw new InvalidOperationException("Varlık bulunamadı.");
            if (varlik.Durum != VarlikDurumu.Stokta) throw new InvalidOperationException("Varlık stokta değil.");

            varlik.Durum = VarlikDurumu.Zimmetli;
            _zimmetler.Add(new ZimmetKaydi
            {
                PersonelId = personelId,
                EnvanterVarlikId = varlikId,
                IslemTipi = ZimmetIslemTipi.Teslim,
                IslemTarihi = DateTime.UtcNow,
                IslemYapanKullanici = islemYapanKullanici
            });
        }

        public void ZimmetIadeAl(int personelId, int varlikId, string islemYapanKullanici)
        {
            var varlik = _varliklar.SingleOrDefault(x => x.Id == varlikId);
            if (varlik == null) throw new InvalidOperationException("Varlık bulunamadı.");
            if (varlik.Durum != VarlikDurumu.Zimmetli) throw new InvalidOperationException("Varlık zimmetli görünmüyor.");

            varlik.Durum = VarlikDurumu.Stokta;
            _zimmetler.Add(new ZimmetKaydi
            {
                PersonelId = personelId,
                EnvanterVarlikId = varlikId,
                IslemTipi = ZimmetIslemTipi.Iade,
                IslemTarihi = DateTime.UtcNow,
                IslemYapanKullanici = islemYapanKullanici
            });
        }

        public IReadOnlyList<EnvanterVarlik> StoktakiVarliklariGetir()
        {
            return _varliklar.Where(x => x.Durum == VarlikDurumu.Stokta).ToList();
        }

        public IReadOnlyList<ZimmetKaydi> PersonelGecmisiniGetir(int personelId)
        {
            return _zimmetler.Where(x => x.PersonelId == personelId)
                             .OrderByDescending(x => x.IslemTarihi)
                             .ToList();
        }
    }
}
