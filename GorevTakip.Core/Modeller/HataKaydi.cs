namespace GorevTakip.Core.Modeller
{
    public class HataKaydi : IsKalemi
    {
        private bool _kritikMi;

        public bool KritikMi
        {
            get { return _kritikMi; }
            set { _kritikMi = value; }
        }

        public override string TurAdi
        {
            get { return "Hata Kaydı"; }
        }

        public HataKaydi(string baslik, string aciklama, bool kritikMi, DateTime? olusturmaTarihi = null)
            : base(baslik, aciklama, olusturmaTarihi)
        {
            KritikMi = kritikMi;
        }

        internal HataKaydi(int id, string baslik, string aciklama, DateTime olusturmaTarihi, IsDurumu durum, bool kritikMi)
            : base(id, baslik, aciklama, olusturmaTarihi, durum)
        {
            KritikMi = kritikMi;
        }

        public override int TeslimSuresiGun()
        {
            return _kritikMi ? 1 : 3;
        }

        public override string ToString()
        {
            return $"{base.ToString()} | Kritik: {(KritikMi ? "Evet" : "Hayır")}";
        }
    }
}
