using System;

namespace TryCatchPratik
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Try-Catch Pratik Uygulaması ===");
            Console.WriteLine("Bir sayı giriniz ve bu sayının karesini görelim!");
            Console.WriteLine();

            try
            {
                // Kullanıcıdan sayı girişi al
                Console.Write("Lütfen bir sayı giriniz: ");
                string kullaniciGirisi = Console.ReadLine();
                
                // String'i double'a çevir (bu işlem hata verebilir)
                double sayi = double.Parse(kullaniciGirisi);
                
                // Sayının karesini hesapla
                double kare = sayi * sayi;
                
                // Sonucu ekrana yazdır
                Console.WriteLine($"Girdiğiniz sayı: {sayi}");
                Console.WriteLine($"Sayının karesi: {kare}");
            }
            catch (FormatException)
            {
                // Geçersiz giriş hatası
                Console.WriteLine("Geçersiz giriş! Lütfen bir sayı giriniz.");
            }
            catch (Exception ex)
            {
                // Diğer beklenmeyen hatalar
                Console.WriteLine($"Beklenmeyen bir hata oluştu: {ex.Message}");
            }
            
            Console.WriteLine();
            Console.WriteLine("Program sona erdi. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
