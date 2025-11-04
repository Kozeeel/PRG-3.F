namespace OOP;

public class Song
{
    private string name { get; set; }
    public string Author { get; set; }
    public int durationSeconds { get; set; }
    public string genre { get; set; }

    public string ShortInfo()
    {
        return $"Autor: {Author} | Název: {name} | Délka: {durationSeconds / 60} : {durationSeconds % 60}";
    }

    public Song(string name, string author, int durationSeconds, string genre)
    {
        this.name = name;
        Author = author;
        this.durationSeconds = durationSeconds;
        this.genre = genre;
    }
}