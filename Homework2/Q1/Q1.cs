namespace Homework2;

class Question1
{
    class Student
    {
        private string _name;
        private int _age;

        public int Age
        {
            get { return _age; }
            set { _age = value; }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public Student(string name, int age)
        {
            Age = age;
            Name = name;
        }

        public void Introduce()
        {
            WriteLine($"Hello , my name is {Name} and I am {Age} years old");
        }
    }

    public static void Q1()
    {
        Student student = new("Ali", 26);
        student.Introduce();
    }
}