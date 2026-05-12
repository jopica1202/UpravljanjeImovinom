using Microsoft.Data.SqlClient;
using UpravljanjeImovinom.Models;

namespace UpravljanjeImovinom.Data
{
    public static class Repository
    {
        // ── VLASNIK ──────────────────────────────────────────────
        public static Vlasnik? Login(string email, string lozinka)
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(
                "SELECT id, ime, prezime, email, lozinka FROM vlasnik WHERE email = @email", conn);
            cmd.Parameters.AddWithValue("@email", email);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            var v = new Vlasnik
            {
                Id = r.GetInt32(0), Ime = r.GetString(1),
                Prezime = r.GetString(2), Email = r.GetString(3),
                Lozinka = r.GetString(4)
            };
            if (!BCrypt.Net.BCrypt.Verify(lozinka, v.Lozinka)) return null;
            return v;
        }

        public static List<Vlasnik> GetVlasnici()
        {
            var list = new List<Vlasnik>();
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("SELECT id, ime, prezime, email FROM vlasnik", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Vlasnik
                {
                    Id = r.GetInt32(0), Ime = r.GetString(1),
                    Prezime = r.GetString(2), Email = r.GetString(3)
                });
            return list;
        }

        public static void DodajVlasnika(Vlasnik v)
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var hash = BCrypt.Net.BCrypt.HashPassword(v.Lozinka);
            var cmd = new SqlCommand(
                "INSERT INTO vlasnik (ime, prezime, email, lozinka) VALUES (@ime, @prez, @email, @loz)", conn);
            cmd.Parameters.AddWithValue("@ime", v.Ime);
            cmd.Parameters.AddWithValue("@prez", v.Prezime);
            cmd.Parameters.AddWithValue("@email", v.Email);
            cmd.Parameters.AddWithValue("@loz", hash);
            cmd.ExecuteNonQuery();
        }

        public static void IzmeniVlasnika(Vlasnik v, bool promeniLozinku)
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            string sql = promeniLozinku
                ? "UPDATE vlasnik SET ime=@ime, prezime=@prez, email=@email, lozinka=@loz WHERE id=@id"
                : "UPDATE vlasnik SET ime=@ime, prezime=@prez, email=@email WHERE id=@id";
            var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ime", v.Ime);
            cmd.Parameters.AddWithValue("@prez", v.Prezime);
            cmd.Parameters.AddWithValue("@email", v.Email);
            cmd.Parameters.AddWithValue("@id", v.Id);
            if (promeniLozinku)
                cmd.Parameters.AddWithValue("@loz", BCrypt.Net.BCrypt.HashPassword(v.Lozinka));
            cmd.ExecuteNonQuery();
        }

        public static void ObrisiVlasnika(int id)
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("DELETE FROM vlasnik WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ── GRADOVI ──────────────────────────────────────────────
        public static List<Grad> GetGradovi()
        {
            var list = new List<Grad>();
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("SELECT id, naziv, ISNULL(poreska_stopa,0) FROM gradovi", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Grad { Id = r.GetInt32(0), Naziv = r.GetString(1), PoreskaStopa = r.GetDecimal(2) });
            return list;
        }

        // ── TIP IMOVINE ───────────────────────────────────────────
        public static List<TipImovine> GetTipovi()
        {
            var list = new List<TipImovine>();
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("SELECT id, vrsta FROM tip_imovine", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new TipImovine { Id = r.GetInt32(0), Vrsta = r.GetString(1) });
            return list;
        }

        // ── ZONE ─────────────────────────────────────────────────
        public static List<ZonaOporezivanja> GetZone()
        {
            var list = new List<ZonaOporezivanja>();
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                SELECT z.id, z.grad_id, g.naziv, z.broj_zone, ISNULL(z.cena_kvadrata,0)
                FROM zona_oporezivanja z
                INNER JOIN gradovi g ON g.id = z.grad_id", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new ZonaOporezivanja
                {
                    Id = r.GetInt32(0), GradId = r.GetInt32(1),
                    NazivGrada = r.GetString(2), BrojZone = r.GetInt32(3),
                    CenaKvadrata = r.GetDecimal(4)
                });
            return list;
        }

        // ── CENE KVADRATA ─────────────────────────────────────────
        public static List<CenaKvadrata> GetCene()
        {
            var list = new List<CenaKvadrata>();
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                SELECT c.id, c.cena, c.zona_id,
                       'Zona ' + CAST(z.broj_zone AS NVARCHAR) + ' – ' + g.naziv,
                       c.tip_id, t.vrsta
                FROM cene_kvadrata c
                INNER JOIN zona_oporezivanja z ON z.id = c.zona_id
                INNER JOIN gradovi g ON g.id = z.grad_id
                INNER JOIN tip_imovine t ON t.id = c.tip_id", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new CenaKvadrata
                {
                    Id = r.GetInt32(0), Cena = r.GetDecimal(1),
                    ZonaId = r.GetInt32(2), NazivZone = r.GetString(3),
                    TipId = r.GetInt32(4), NazivTipa = r.GetString(5)
                });
            return list;
        }

        // ── IMOVINA ───────────────────────────────────────────────
        public static List<Imovina> GetImovinaVlasnika(int vlasnikId)
        {
            var list = new List<Imovina>();
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                SELECT i.id, i.vlasnik_id, i.adresa, i.cena_id, i.povrsina,
                       t.vrsta,
                       'Zona ' + CAST(z.broj_zone AS NVARCHAR),
                       g.naziv,
                       c.cena,
                       ISNULL(g.poreska_stopa, 0)
                FROM imovina i
                INNER JOIN cene_kvadrata c ON c.id = i.cena_id
                INNER JOIN zona_oporezivanja z ON z.id = c.zona_id
                INNER JOIN gradovi g ON g.id = z.grad_id
                INNER JOIN tip_imovine t ON t.id = c.tip_id
                WHERE i.vlasnik_id = @vid", conn);
            cmd.Parameters.AddWithValue("@vid", vlasnikId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Imovina
                {
                    Id = r.GetInt32(0), VlasnikId = r.GetInt32(1),
                    Adresa = r.GetString(2), CenaId = r.GetInt32(3),
                    Povrsina = r.GetDecimal(4), NazivTipa = r.GetString(5),
                    NazivZone = r.GetString(6), NazivGrada = r.GetString(7),
                    CenaPoKvadratu = r.GetDecimal(8), PoreskaStopa = r.GetDecimal(9)
                });
            return list;
        }

        public static List<Imovina> GetSvaImovina()
        {
            var list = new List<Imovina>();
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(@"
                SELECT i.id, i.vlasnik_id, i.adresa, i.cena_id, i.povrsina,
                       t.vrsta,
                       'Zona ' + CAST(z.broj_zone AS NVARCHAR),
                       g.naziv,
                       c.cena,
                       ISNULL(g.poreska_stopa, 0)
                FROM imovina i
                INNER JOIN cene_kvadrata c ON c.id = i.cena_id
                INNER JOIN zona_oporezivanja z ON z.id = c.zona_id
                INNER JOIN gradovi g ON g.id = z.grad_id
                INNER JOIN tip_imovine t ON t.id = c.tip_id", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Imovina
                {
                    Id = r.GetInt32(0), VlasnikId = r.GetInt32(1),
                    Adresa = r.GetString(2), CenaId = r.GetInt32(3),
                    Povrsina = r.GetDecimal(4), NazivTipa = r.GetString(5),
                    NazivZone = r.GetString(6), NazivGrada = r.GetString(7),
                    CenaPoKvadratu = r.GetDecimal(8), PoreskaStopa = r.GetDecimal(9)
                });
            return list;
        }

        public static void DodajImovinu(Imovina im)
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(
                "INSERT INTO imovina (vlasnik_id, adresa, cena_id, povrsina) VALUES (@vid, @adr, @cid, @pov)", conn);
            cmd.Parameters.AddWithValue("@vid", im.VlasnikId);
            cmd.Parameters.AddWithValue("@adr", im.Adresa);
            cmd.Parameters.AddWithValue("@cid", im.CenaId);
            cmd.Parameters.AddWithValue("@pov", im.Povrsina);
            cmd.ExecuteNonQuery();
        }

        public static void IzmeniImovinu(Imovina im)
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand(
                "UPDATE imovina SET adresa=@adr, cena_id=@cid, povrsina=@pov WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@adr", im.Adresa);
            cmd.Parameters.AddWithValue("@cid", im.CenaId);
            cmd.Parameters.AddWithValue("@pov", im.Povrsina);
            cmd.Parameters.AddWithValue("@id", im.Id);
            cmd.ExecuteNonQuery();
        }

        public static void ObrisiImovinu(int id)
        {
            using var conn = DbHelper.GetConnection();
            conn.Open();
            var cmd = new SqlCommand("DELETE FROM imovina WHERE id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
