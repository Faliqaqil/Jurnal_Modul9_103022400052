using Modul9_103022400052;
using System;
using System.Collections.Generic;
using System.Numerics;

class Program {
    static void Main(string[] args) { 
        BankTransferConfig banktranserconfig = new BankTransferConfig();

        if (banktranserconfig.config.lang == "en")
        {
            Console.WriteLine("Please insert the amount of money to \r\ntransfer:");
        }
        else if (banktranserconfig.config.lang == "id") {
            Console.WriteLine("Masukan jumlah uang yang akan di transfer");
        }
        int harga = (int)Convert.ToDouble(Console.ReadLine());
        int totalBiaya = 0;

        if (harga <= banktranserconfig.config.transfer.threshold)
        {
            totalBiaya = banktranserconfig.config.transfer.low_fee + harga;
        }
        else if (harga > banktranserconfig.config.transfer.threshold) { 
            
        }
    }
}