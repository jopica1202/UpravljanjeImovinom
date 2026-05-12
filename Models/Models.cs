namespace UpravljanjeImovinom.Models
{
    public class Vlasnik
    {
        public int Id { get; set; }
        public string Ime { get; set; } = "";
        public string Prezime { get; set; } = "";
        public string Email { get; set; } = "";
        public string Lozinka { get; set; } = "";
        public string PunoIme => $"{Ime} {Prezime}";
    }

    public class Grad
    {
        public int Id { get; set; }
        public string Naziv { get; set; } = "";
        public decimal PoreskaStopa { get; set; }
        public override string ToString() => Naziv;
    }

    public class TipImovine
    {
        public int Id { get; set; }
        public string Vrsta { get; set; } = "";
        public override string ToString() => Vrsta;
    }

    public class ZonaOporezivanja
    {
        public int Id { get; set; }
        public int GradId { get; set; }
        public string NazivGrada { get; set; } = "";
        public int BrojZone { get; set; }
        public decimal CenaKvadrata { get; set; }
        public override string ToString() => $"Zona {BrojZone} – {NazivGrada}";
    }

    public class CenaKvadrata
    {
        public int Id { get; set; }
        public decimal Cena { get; set; }
        public int ZonaId { get; set; }
        public string NazivZone { get; set; } = "";
        public int TipId { get; set; }
        public string NazivTipa { get; set; } = "";
        public override string ToString() => $"{NazivTipa} – Zona {NazivZone} ({Cena:N2} RSD/m²)";
    }

    public class Imovina
    {
        public int Id { get; set; }
        public int VlasnikId { get; set; }
        public string Adresa { get; set; } = "";
        public int CenaId { get; set; }
        public decimal Povrsina { get; set; }

        // Joined info
        public string NazivTipa { get; set; } = "";
        public string NazivZone { get; set; } = "";
        public string NazivGrada { get; set; } = "";
        public decimal CenaPoKvadratu { get; set; }
        public decimal PoreskaStopa { get; set; }

        public decimal UkupnaVrednost => Povrsina * CenaPoKvadratu;
        public decimal GodisnjiPorez => UkupnaVrednost * (PoreskaStopa / 100);
    }
}
