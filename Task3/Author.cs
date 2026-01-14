public class Author
{
    private string name;
    private int age;
    private string nationality;

    public Author(){}
    public Author(string name , int age)
    {
        this.name = name;
    }
    public Author(string name , int age , string nationality)
    {
        this.name = name;
        this.age = age;
        this.nationality = nationality;
    }
    public string GetName()
    {
        return name;
    }
    public int GetAge()
    {
        return age;
    }
    public string GetNationality()
    {
        return nationality;
    }
    public void Introduce()
    {
        System.Console.WriteLine($"Меня зовут {name}. Мне {age} лет. Я из {nationality}");
    }
    public void CelebrateBirthday()
    {
        age += 1;
    }
}