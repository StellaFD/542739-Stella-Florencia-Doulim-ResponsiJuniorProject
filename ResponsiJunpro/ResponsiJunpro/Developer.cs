using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResponsiJunpro
{
    internal abstract class Developer
    {
        private readonly string nama;
        public string Nama => nama;
        public int IdProyek { get; }
        public int Fitur { get; }
        public int Bug { get; }
        public abstract string Kontrak { get; }

        protected Developer(string nama, int idProyek, int fitur, int bug)
        {
            this.nama = nama;
            IdProyek = idProyek;
            Fitur = fitur;
            Bug = bug;
        }

        public abstract int Skor();
        public abstract decimal Gaji();
        public static Developer DariKontrak(string kontrak, string nama, int proyek, int fitur, int bug)
        {
            switch (kontrak)
            {
                case "Fulltime":
                    return new Fulltime(nama, proyek, fitur, bug);
                case "Freelance":
                    return new Freelance(nama, proyek, fitur, bug);
                default:
                    throw new ArgumentException("Kontrak tidak valid");
            }
        }

    }

    internal sealed class Fulltime : Developer
    {
        public Fulltime(string nama, int idProyek, int fitur, int bug) : base(nama, idProyek, fitur, bug) { }
        public override string Kontrak => "Fulltime";
        public override int Skor() => Math.Max (0, 10 * Fitur - 5 * Bug);
        public override decimal Gaji() => 5_000_000m + 20_000m * Skor();
    }

    internal sealed class Freelance : Developer
    {
        public Freelance(string nama, int idProyek, int fitur, int bug) : base(nama, idProyek, fitur, bug) { }
        public override string Kontrak => "Freelance";
        public override int Skor()
        {
            if (Fitur == 0)
                return 0;
                decimal nilai = 100m * (1m - 2m * Bug / (3m * Fitur));
                return Math.Max(0, (int)Math.Round(nilai, 0, MidpointRounding.AwayFromZero));
        }
        public override decimal Gaji()
        {
            int skor = Skor();
            decimal tarif = skor >= 80 ? 500_000m
                : skor >= 50 ? 400_000m
                : 250_000m;
            return tarif * Fitur;
        }
    }
}
