public static class Program
{
    public static void Main()
    {
        MyClass person = new MyClass("lol", 88);
        person.ShowInfo();
    }

    public class MyClass
    {
        private string name;
        private int age;

        public MyClass(string name, int age)
        {
            this.name = name;
            this.age = age;
     }
         public void ShowInfo()
          {
                Console.WriteLine($"Name: {name}, Age: {age}");
          }             

    }
}
