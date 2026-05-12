using UpravljanjeImovinom.Data;
using UpravljanjeImovinom.Forms;

namespace UpravljanjeImovinom
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            if (!DbHelper.TestConnection())
            {
                MessageBox.Show(
                    "Nije moguće uspostaviti vezu sa bazom podataka.\n\n" +
                    "Proverite da li SQL Server Express radi i da baza 'SamostalniProjekat' postoji.",
                    "Greška konekcije",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                var login = new FormPrijava();
                if (login.ShowDialog() != DialogResult.OK) break;

                var glavna = new FormGlavni(login.PrijavljeniVlasnik!);
                Application.Run(glavna);
                // After close → loop back to login
            }
        }
    }
}
