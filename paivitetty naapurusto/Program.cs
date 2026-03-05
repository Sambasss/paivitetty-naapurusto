using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text.Json;
using System.Security.Cryptography.X509Certificates;

namespace paivitetty_naapurusto
{
    public class Henkilo
    {
        public string Nimi { get; set; }
        public int KodinNumero { get; set; }

        public Henkilo(string nimi, int kodinnumero)
        {
            Nimi = nimi;
            KodinNumero = kodinnumero;
        }
        public virtual void TulostaTiedot()
        {
            Console.WriteLine($"Nimi: {Nimi}, Kodin numero: {KodinNumero}");
        }
    }

    public class Asukas : Henkilo
    {
        public string Lemmikki { get; set; }

        public Asukas(string nimi, int kodinnumero, string lemmikki)
            : base(nimi, kodinnumero)
        {
            Lemmikki = lemmikki;
        }

        public override void TulostaTiedot()
        {
            Console.WriteLine($"Nimi: {Nimi}, Kodin numero: {KodinNumero}, Lemmikki: {Lemmikki}");
        }

        public class Naapurusto
        {
            private List<Henkilo> _henkilot = new List<Henkilo>();
            public int IhmisiaYhteensa
            {
                get { return _henkilot.Count; }
            }

            public void LisaaHenkilo(Henkilo henkilo)
            {
                _henkilot.Add(henkilo);
            }

            public void PoistaHenkilo(string nimi)
            {
                var poistettava = _henkilot.FirstOrDefault(h => h.Nimi == nimi);
                if (poistettava != null)
                {
                    _henkilot.Remove(poistettava);
                }
            }

            public void TallennaJsoniin(string tiedostoHaku)
            {
                var json = JsonSerializer.Serialize(_henkilot, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                File.WriteAllText(tiedostoHaku, json);
            }

            public void LataaJsonista(string tiedostoHaku)
            {
                if (!File.Exists(tiedostoHaku))
                    return;

                var json = File.ReadAllText(tiedostoHaku);
                _henkilot = JsonSerializer.Deserialize<List<Henkilo>>(json)
                    ?? new List<Henkilo>();
            }
            public void TulostaAsukkaat()
            {
                foreach (var henkilo in _henkilot)
                {
                    henkilo.TulostaTiedot();
                }
            }

            public interface InterTulostettava
            {
                void TulostaTiedot();
            }
        }
        class Program
        {
            static void Main()
            {
                Naapurusto naapurusto = new Naapurusto();
                string naapuritiedosto = "naapurustonasukkaat.json";

                naapurusto.LisaaHenkilo(new Henkilo("Matti Meikäläinen", 12));
                naapurusto.LisaaHenkilo(new Asukas("Liisa Lahtinen", 14, "Sisilisko"));

                naapurusto.TulostaAsukkaat();

                Console.WriteLine($"Asukkaita yhteensä: {naapurusto.IhmisiaYhteensa}");
                naapurusto.TallennaJsoniin(naapuritiedosto);
            }
        }
    }
}