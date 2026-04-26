using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace TP_MODUL9_103022400096
{
    public class Config
    {
        public string satuan_suhu { get; set; }
        public int batas_hari_demam { get; set; }
        public string pesan_ditolak { get; set; }
        public string pesan_diterima { get; set; }


        public Config() { }
        public Config(string satuan, int batas, string ditolak, string diterima)
        {
            satuan_suhu = satuan;
            batas_hari_demam = batas;
            pesan_ditolak = ditolak;
            pesan_diterima = diterima;
        }
    }
    internal class CovidConfig
    {
        public Config config { get; set; }
        private const string path = "covid_config.json";

        public CovidConfig() {
            ReadConfig();
        }

        private void ReadConfig()
        {
            if (File.Exists(path))
            {
                string jsonString = File.ReadAllText(path);
                config = JsonSerializer.Deserialize<Config>(jsonString);
            }
            else
            {
                config = new Config(
                    "celcius",
                    14,
                    "Anda tidak diperbolehkan masuk ke dalam gedung ini",
                    "Anda diperbolehkan untuk masuk ke dalam gedung ini"
                );
            }
        }

        public void UbahSatuan()
        {
            config.satuan_suhu = (config.satuan_suhu == "celcius") ? "fahrenheit" : "celcius";
        }
    }
}
