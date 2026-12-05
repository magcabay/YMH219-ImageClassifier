using VeriUretici;

// Kullanım: dotnet run --project VeriUretici -- VeriSeti
string kok = args.Length > 0 ? args[0] : "VeriSeti";
string[] kategoriler = { "Daire", "Kare", "Ucgen" };

SekilCizici cizici = new SekilCizici(219);

foreach ((string bolum, int adet) in new[] { ("Egitim", 60), ("Test", 15) })
{
    foreach (string kategori in kategoriler)
    {
        string klasor = Path.Combine(kok, bolum, kategori);
        Directory.CreateDirectory(klasor);

        for (int i = 1; i <= adet; i++)
            cizici.Ciz(kategori, Path.Combine(klasor, $"{kategori.ToLowerInvariant()}_{i:000}.png"));

        Console.WriteLine($"{bolum}/{kategori}: {adet} görüntü");
    }
}
