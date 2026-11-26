using Bogus;
using System.Collections;
using System.Text;
using Task1;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;
Console.WriteLine("1.Які методи містяться у базовому класі System.Object?");
Console.WriteLine("2.Навіщо використовуються generics?");
Console.WriteLine("3. Яку проблему вирішує повторне використання коду через наслідування?");
Console.WriteLine("4. Для чого використовують бібліотеку Bogus?");
Console.WriteLine("5. Для чого використовують бібліотеку Bogus?");
Console.WriteLine("6. Що означає ключове слово sealed?");

//питання 1 і 3
//наслідування Dog і Cat наслідують Animals
//наслідування використовується для того, щоб не повторювати код, один раз прописали в батьківському класі
Animals murchuk = new Cat(petName: "Мохнатий", age: 2, sex: true);

Animals sveta = new Cat(petName: "Свєта", age: 2, sex: true);

Console.WriteLine(sveta);
Console.WriteLine(murchuk);

if (sveta.Equals(murchuk))
{
    Console.WriteLine("sveta == murchuk");
}
else
{
    Console.WriteLine("sveta != murchuk");
}

Animals barsik = new Dog(petName: "Свєта", age: 2, sex: true);

Console.WriteLine(sveta);

//питання 2
//може зберігати будь-які типи
ArrayList list = new ArrayList();
list.Add(12);
list.Add("Сало");
list.Add(new Animals(petName: "Вова",age: 12,sex: true));

//зберігає тільки котиків (об'єкти з класу Cat)
List<Cat> items = new List<Cat>();
items.Add(new Cat(petName: "Рижий", age: 1, sex: true));

//питання 3
//Bogus використувається для генерації даних, наприклад, ім'я, прізвище, номер телефону
//особливість в тому, що підтримується українська мова і всі дані для генерації вже записані в Bogus
//нам не потрібно вписувати вручну, чим він буде заповнювати дані

List<People> lists = new List<People>();

var facker = new Faker("uk");
for(int i =0; i < 5; i++)
{
    var name = facker.Name.FirstName();
    People item = new People()
    {
        Name = facker.Name.FirstName(),
        LName = facker.Name.LastName(),
        Phone = facker.Phone.PhoneNumber()
    };
    lists.Add(item);
}

foreach (var item in lists)
{
    Console.WriteLine(item);
}

//питання 6
//sealed використовується для заборони
//Наприклад:
//public sealted class Animals
//цей клас ніхто не зможе наслідувати, завдяки sealted це забороняється
//якщо спробувати, щоб, наприклад клас Cat наслідував Animal, то буде помилка