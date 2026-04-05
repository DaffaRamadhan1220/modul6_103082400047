using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("     TUGAS JURNAL MODUL 6 - DBC");
        Console.WriteLine("==========================================");
        Console.WriteLine();

        
        string namaPraktikan = "Daffa";  

        
        Console.WriteLine("=== MEMBUAT USER DAN 10 VIDEO ===");
        Console.WriteLine();

        SayaTubeUser user = new SayaTubeUser(namaPraktikan);

        string[] filmBagus = {
            "The Shawshank Redemption",
            "The Godfather",
            "The Dark Knight",
            "Pulp Fiction",
            "Forrest Gump",
            "Inception",
            "Fight Club",
            "The Matrix",
            "Goodfellas",
            "Interstellar"
        };

        for (int i = 0; i < filmBagus.Length; i++)
        {
            string judul = $"Review Film {filmBagus[i]} oleh {namaPraktikan}";
            SayaTubeVideo video = new SayaTubeVideo(judul);

            
            video.IncreasePlayCount(100000);
            user.AddVideo(video);
        }

       
        user.PrintAllVideoPlaycount();

        Console.WriteLine();

        
        Console.WriteLine("=== UJI PRECONDITION ===");
        Console.WriteLine();

        
        try
        {
            Console.WriteLine("1. Menguji judul video null:");
            SayaTubeVideo videoNull = new SayaTubeVideo(null);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   ✓ Error: {ex.Message}");
        }
        Console.WriteLine();

        
        try
        {
            Console.WriteLine("2. Menguji judul video > 200 karakter:");
            string judulPanjang = new string('A', 250);
            SayaTubeVideo videoPanjang = new SayaTubeVideo(judulPanjang);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   ✓ Error: {ex.Message}");
        }
        Console.WriteLine();

        
        try
        {
            Console.WriteLine("3. Menguji username null:");
            SayaTubeUser userNull = new SayaTubeUser(null);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   ✓ Error: {ex.Message}");
        }
        Console.WriteLine();

        
        try
        {
            Console.WriteLine("4. Menguji username > 100 karakter:");
            string usernamePanjang = new string('B', 150);
            SayaTubeUser userPanjang = new SayaTubeUser(usernamePanjang);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   ✓ Error: {ex.Message}");
        }
        Console.WriteLine();

        
        try
        {
            Console.WriteLine("5. Menguji input play count negatif:");
            SayaTubeVideo video = new SayaTubeVideo("Video Test");
            video.IncreasePlayCount(-100);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   ✓ Error: {ex.Message}");
        }
        Console.WriteLine();

        
        try
        {
            Console.WriteLine("6. Menguji input play count > 25.000.000:");
            SayaTubeVideo video = new SayaTubeVideo("Video Test");
            video.IncreasePlayCount(30000000);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   ✓ Error: {ex.Message}");
        }
        Console.WriteLine();

        
        try
        {
            Console.WriteLine("7. Menguji penambahan video null ke user:");
            SayaTubeUser userTest = new SayaTubeUser("TestUser");
            userTest.AddVideo(null);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   ✓ Error: {ex.Message}");
        }
        Console.WriteLine();

        
        Console.WriteLine("=== UJI EXCEPTION (OVERFLOW) ===");
        Console.WriteLine();

        try
        {
            Console.WriteLine("Menguji overflow dengan menambah play count hingga melebihi int.MaxValue:");
            SayaTubeVideo videoOverflow = new SayaTubeVideo("Video untuk Test Overflow");

            

            Console.WriteLine("   Menambahkan play count sebanyak 86 x 25.000.000...");

            for (int i = 0; i < 86; i++)
            {
                videoOverflow.IncreasePlayCount(25000000);

                
                if ((i + 1) % 10 == 0)
                {
                    Console.WriteLine($"   Progress: {i + 1} kali ditambah, current playCount = {videoOverflow.GetPlayCount():N0}");
                }
            }

            
            Console.WriteLine($"   Final playCount: {videoOverflow.GetPlayCount():N0}");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine($"   ✓ Overflow terdeteksi: {ex.Message}");
            Console.WriteLine("   (checked keyword berhasil menangkap overflow)");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   ✓ Error: {ex.Message}");
        }

        Console.WriteLine();

        
        Console.WriteLine("=== UJI POSTCONDITION ===");
        Console.WriteLine();
        Console.WriteLine("Postcondition: Jumlah video maksimal yang di-print adalah 8 pada method PrintAllVideoPlaycount()");
        Console.WriteLine();

        
        Console.WriteLine("Membuat user dengan 15 video untuk menguji postcondition:");
        SayaTubeUser userPostTest = new SayaTubeUser("TestUserPost");
        for (int i = 1; i <= 15; i++)
        {
            SayaTubeVideo video = new SayaTubeVideo($"Test Video ke-{i}");
            video.IncreasePlayCount(1000);
            userPostTest.AddVideo(video);
        }
        userPostTest.PrintAllVideoPlaycount();

        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine("     SEMUA UJI COBA SELESAI");
        Console.WriteLine("==========================================");
        Console.WriteLine();
        Console.WriteLine("Kesimpulan:");
        Console.WriteLine("✓ Semua precondition terpenuhi");
        Console.WriteLine("✓ Exception overflow berhasil diuji dengan checked keyword");
        Console.WriteLine("✓ Postcondition (maksimal print 8 video) berhasil diuji");

        Console.WriteLine("\nTekan sembarang tombol untuk keluar...");
        Console.ReadKey();
    }
}