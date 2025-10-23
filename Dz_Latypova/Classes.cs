
public abstract class Person
{
    public string Name { get; }           // Свойство только для чтения
    public int Age { get; set; }               // Свойство для чтения и записи
    public string Gender { get; }
    public string Nationality { get; set; }

    public Person(string name, int age, string gender, string nationality)
    {
        Name = name;
        Age = age;
        Gender = gender;
        Nationality = nationality;
    }

    public abstract void DisplayInfo();        // Абстрактный метод

    public void Speak()
    {
        Console.WriteLine($"{Name} говорит: Здравствуйте!");
    }

    public void Eat()
    {
        Console.WriteLine($"{Name} ест в столовой лагеря.");
    }

    public void Sleep()
    {
        Console.WriteLine($"{Name} спит в палатке.");
    }

    public void Move(string place)
    {
        Console.WriteLine($"{Name} перемещается в {place}.");
    }
}

// Наследник 1
public class Refugee : Person
{
    public int TentNumber { get; set; }
    public string FamilyStatus { get; set; }

    //Первый конструктор
    public Refugee(string name, int age, string gender, string nationality, int tentNumber): base(name, age, gender, nationality)
    {
        TentNumber = tentNumber;
        FamilyStatus = "Один";
    }

    // Второй конструктор
    public Refugee(string name, int age, string gender, string nationality, int tentNumber, string familyStatus)
        : base(name, age, gender, nationality)
    {
        TentNumber = tentNumber;
        FamilyStatus = familyStatus;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Беженец: {Name}, {Age} лет, {Gender}, из {Nationality}, палатка №{TentNumber}, семейное положение: {FamilyStatus}");
    }

    public void RequestAid()
    {
        Console.WriteLine($"{Name} обращается за гуманитарной помощью.");
    }

    public void AttendMeeting()
    {
        Console.WriteLine($"{Name} присутствует на собрании лагеря.");
    }

    public void WorkInCamp()
    {
        Console.WriteLine($"{Name} помогает убирать территорию лагеря.");
    }
}

// Наследник 2
public class Volunteer : Person
{
    public string Organization { get; set; }
    public string Role { get; set; }

    //Первый коонструктор
    public Volunteer(string name, int age, string gender, string nationality, string organization)
        : base(name, age, gender, nationality)
    {
        Organization = organization;
        Role = "Помощник";
    }
    //Второй конструктор
    public Volunteer(string name, int age, string gender, string nationality, string organization, string role)
        : base(name, age, gender, nationality)
    {
        Organization = organization;
        Role = role;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"Волонтер: {Name}, {Age} лет, {Gender}, из {Nationality}, организация: {Organization}, роль: {Role}");
    }

    public void DistributeFood()
    {
        Console.WriteLine($"{Name} раздает еду беженцам.");
    }

    public void RegisterRefugee(Refugee r)
    {
        Console.WriteLine($"{Name} регистрирует беженца {r.Name}.");
    }

    public void GiveMedicalHelp()
    {
        Console.WriteLine($"{Name} оказывает первую помощь нуждающимся.");
    }
}

// Дополнительный класс
public class Camp
{
    public string Name { get; set; }
    public int Capacity { get; set; }
    public string Location { get; set; }
    public int RefugeeCount { get; private set; }

    public Camp(string name, int capacity, string location)
    {
        Name = name;
        Capacity = capacity;
        Location = location;
        RefugeeCount = 0;
    }

    public void AdmitRefugee(Refugee r)
    {
        if (RefugeeCount < Capacity)
        {
            RefugeeCount++;
            Console.WriteLine($"{r.Name} принят в лагерь {Name}.");
        }
        else
        {
            Console.WriteLine($"Лагерь {Name} переполнен");
        }
    }

    public void ShowCampInfo()
    {
        Console.WriteLine($"Лагерь '{Name}' ({Location}), вместимость: {Capacity}, проживает: {RefugeeCount}.");
    }

    public void HoldMeeting()
    {
        Console.WriteLine($"В лагере {Name} проводится собрание.");
    }

    public void DeliverSupplies()
    {
        Console.WriteLine($"В лагерь {Name} поступили новые запасы провизии.");
    }
}


