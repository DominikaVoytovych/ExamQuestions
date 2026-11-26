namespace Task1;

public class Cat : Animals
{
    public Cat(string petName, int age, bool sex) : base(petName, age, sex)
    {

    }


    //метод для порівняння двох котів
    public override bool Equals(object? obj)
    {
        //для цього виконуємо unboxing
        if(obj is Cat)
        {
            var cat = (Cat)obj;
            if(cat._age == _age && cat._sex == _sex)
            {
                return true;
            }
        }
        return base.Equals(obj);
    }
}
