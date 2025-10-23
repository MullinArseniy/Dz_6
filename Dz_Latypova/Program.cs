
public class Program
{
    public static void Main(string[] args)
    {
        Refugee r1 = new Refugee("Али", 30, "Мужчина", "Сирия", 5, "Семейный");
        Volunteer v1 = new Volunteer("Мария", 25, "Женщина", "Россия", "Красный Крест", "Медсестра");
        Camp camp1 = new Camp("Надежда", 100, "Турция");

        camp1.AdmitRefugee(r1);
        camp1.ShowCampInfo();
        
        Console.WriteLine();
        
        r1.DisplayInfo();
        v1.DisplayInfo();

        Console.WriteLine();

        r1.RequestAid();
        v1.DistributeFood();

        Console.WriteLine();

        r1.Speak();
        v1.Speak();

        camp1.HoldMeeting();
    }
}
