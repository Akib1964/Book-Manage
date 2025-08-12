using System;
class program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("provide your book title:");
        string ti = Console.ReadLine();
        Console.WriteLine("enter author name:");
        string au = Console.ReadLine();
        Console.WriteLine("publishing year:");  
        int ye = Convert.ToInt32(Console.ReadLine());
        book obj1 = new book(ti, au, ye);
        obj1.showinfo();
    }
}
public class book
{
    public string title;
    public string author;
    public int year;
    public book(string t, string a, int y)
    {
        title = t;
        author = a;
        year = y;
    }
    public void showinfo()
    {
        Console.WriteLine($"title is:{title},author is:{author},publishing year:{year}");
    }
}