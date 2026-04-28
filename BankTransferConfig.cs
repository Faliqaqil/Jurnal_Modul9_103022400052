using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Modul9_103022400052
{
    public class ConfigData {
        public string lang { get; set; }
        public Transfer transfer { get; set; }
        public List<string> methods { get; set; }
        public Confirmation confirmation { get; set; }
        public ConfigData() { }
        public ConfigData(string lang, Transfer transfer, 
            List<string> methods, Confirmation confirmation) {
            this.lang = lang;
            this.transfer = transfer;
            this.methods = methods;
            this.confirmation = confirmation;
        }
    }

    public class Transfer
    { 
        public double threshold { get; set; }
        public double low_fee { get; set; }
        public double high_fee { get; set; }

        public Transfer() { }
        public Transfer(double threshold, double low_fee, double high_fee)
        {
            this.threshold = threshold;
            this.low_fee = low_fee;
            this.high_fee = high_fee;
        }
    }



    public class Confirmation
    { 
        public string en { get; set; }
        public string id { get;set; }
    }

    public class BankTransferConfig
    {
        public ConfigData config;
        private const string filePath = "bank_transfer_config.json";
        public BankTransferConfig()
        {
            try
            {
                ReadConfigFile();
            }
            catch (Exception)
            {
                SetDefault();
                WriteConfigFile();
            }
        }
        private void ReadConfigFile() {
            string configJsonData = File .ReadAllText(filePath);
            config = JsonSerializer.Deserialize<ConfigData>(configJsonData);
        }

        private void WriteConfigFile() {
            JsonSerializerOptions options = new JsonSerializerOptions()
            {
                WriteIndented = true
            };
            string jsonString = JsonSerializer.Serialize(config, options);
            File.WriteAllText(filePath, jsonString);
        }

        private void SetDefault() {
            config = new ConfigData();
            config.lang = "en";
            Transfer transfer = new Transfer(25000000,6500,15000);
            config.transfer = transfer;
            List<string> isi = new List<string>();
            isi.Add ("RTO (real-time)");
            isi.Add("SKN");
            isi.Add("RTGS");
            isi.Add("BI FAST");
            config.methods = isi;
            Confirmation confirmation = new Confirmation();
            confirmation.en = "en";
            confirmation.id = "ya";
            confirmation = new Confirmation();
        }
    }
}
