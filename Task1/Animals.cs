
namespace Task1;

public class Animals
{
    public string _petName = null!;
    public  int _age;
    public bool _sex;

    public Animals()
    {
        _petName = "Без клички";
        _age = 0;
        _sex = false;
    }
    public Animals(string petName, int age, bool sex)
    {
        _petName = petName;
        _age = age;
        _sex = sex;
    }

    public override string ToString() =>
        $"Кличка: {_petName}\n Вік: {_age}\nСтать: {(_sex ? "Хлопчик" : "Дівчинка")}\n";
}
