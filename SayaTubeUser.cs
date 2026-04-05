using System;
using System.Collections.Generic;

public class SayaTubeUser
{
    private int id;
    private List<SayaTubeVideo> uploadedVideos;
    public string Username { get; private set; }

    
    public SayaTubeUser(string username)
    {
        
        if (username == null)
            throw new ArgumentNullException("username", "Nama username tidak boleh null");
        if (username.Length > 100)
            throw new ArgumentException("Nama username maksimal 100 karakter", "username");

        Random rand = new Random();
        this.id = rand.Next(10000, 99999);
        this.Username = username;
        this.uploadedVideos = new List<SayaTubeVideo>();
    }

   
    public int GetTotalVideoPlayCount()
    {
        int total = 0;
        foreach (var video in uploadedVideos)
        {
            total += video.GetPlayCount();
        }
        return total;
    }

    
    public void AddVideo(SayaTubeVideo video)
    {
        
        if (video == null)
            throw new ArgumentNullException("video", "Video yang ditambahkan tidak boleh null");
        if (video.GetPlayCount() >= int.MaxValue)
            throw new Exception("Video yang ditambahkan punya playCount yang kurang dari bilangan integer maksimum");

        uploadedVideos.Add(video);
    }

    
    public void PrintAllVideoPlaycount()
    {
        Console.WriteLine($"User: {Username}");
        Console.WriteLine();

        
        int maxPrint = Math.Min(8, uploadedVideos.Count);

        for (int i = 0; i < maxPrint; i++)
        {
            Console.WriteLine($"Video {i + 1} judul: {uploadedVideos[i].GetTitle()}");
        }

        if (uploadedVideos.Count > 8)
        {
            Console.WriteLine($"... dan {uploadedVideos.Count - 8} video lainnya");
        }

        Console.WriteLine();
        Console.WriteLine($"Total Play Count: {GetTotalVideoPlayCount()}");
    }

    
    public int GetVideoCount()
    {
        return uploadedVideos.Count;
    }
}