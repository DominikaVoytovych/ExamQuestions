namespace Task1;

public class People
{
    public string Name { get; set; } = null!;
    public string LName { get; set; } = null!;
    public string Phone { get; set; } = null!;

    public override string ToString() =>
        $"\nІм'я: {Name}\n Прізвище: {LName}\n Номер: {Phone}";
}
