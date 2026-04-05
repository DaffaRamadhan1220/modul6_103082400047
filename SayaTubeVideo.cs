using System;

public class SayaTubeVideo
{
    private int id;
    private string title;
    private int playCount;

    
    public SayaTubeVideo(string title)
    {
        
        if (title == null)
            throw new ArgumentNullException("title", "Judul video tidak boleh null");
        if (title.Length > 200)
            throw new ArgumentException("Judul video maksimal 200 karakter", "title");

        Random rand = new Random();
        this.id = rand.Next(10000, 99999);
        this.title = title;
        this.playCount = 0;
    }

    
    public void IncreasePlayCount(int increment)
    {
        
        if (increment < 0)
            throw new ArgumentException("Input play count tidak boleh negatif", "increment");
        if (increment > 25000000)
            throw new ArgumentException("Input penambahan play count maksimal 25.000.000 per panggilan", "increment");

        
        checked
        {
            
            if (playCount > int.MaxValue - increment)
                throw new OverflowException("Play count melebihi batas maksimum integer");

            playCount += increment;
        }
    }

    
    public void PrintVideoDetails()
    {
        Console.WriteLine($"  ID Video: {id}");
        Console.WriteLine($"  Judul: {title}");
        Console.WriteLine($"  Play Count: {playCount}");
    }

    
    public int GetPlayCount()
    {
        return playCount;
    }

   
    public string GetTitle()
    {
        return title;
    }
}