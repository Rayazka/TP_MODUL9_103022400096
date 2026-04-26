namespace TP_MODUL9_103022400096
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CovidConfig covidConfig = new CovidConfig();
            Console.Write($"Berapa suhu badan anda saat ini? Dalam nilai <{covidConfig.config.satuan_suhu}>: ");
            double inputSuhu = Convert.ToDouble(Console.ReadLine());

            Console.Write("Berapa hari yang lalu (perkiraan) anda terakhir memiliki gejala demam? ");
            int inputHari = Convert.ToInt32(Console.ReadLine());

            bool statusSuhu = false;
            if (covidConfig.config.satuan_suhu == "celcius")
            {
                statusSuhu = (inputSuhu >= 36.5 && inputSuhu <= 37.5);
            }
            else if (covidConfig.config.satuan_suhu == "fahrenheit")
            {
                statusSuhu = (inputSuhu >= 97.7 && inputSuhu <= 99.5);
            }

            bool statusHari = (inputHari < covidConfig.config.batas_hari_demam);

            if (statusSuhu && statusHari)
            {
                Console.WriteLine("\n" + covidConfig.config.pesan_diterima);
            }
            else
            {
                Console.WriteLine("\n" + covidConfig.config.pesan_ditolak);
            }

            Console.WriteLine("\n--- Demo Ubah Satuan ---");
            Console.WriteLine($"Satuan saat ini: {inputSuhu} {covidConfig.config.satuan_suhu}");
            covidConfig.UbahSatuan();
            Console.WriteLine($"Satuan setelah diubah: {9/5 * inputSuhu + 32} {covidConfig.config.satuan_suhu}");
        }
    }
}