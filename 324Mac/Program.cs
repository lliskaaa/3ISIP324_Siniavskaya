// ReSharper disable All
using System;
using System.Collections.Generic;
using System.Linq;

namespace _3ISIP324_Siniavskaya
{
    public enum Gender //просто захотела
    {
        Мужской = 1,
        Женский
    }
    class Person //Абстракция (выбраны самые важные поля)
    {
        private static int nextID = 1;
        public int ID { get; private set; } //Инкапсуляция
        public string Name { get; set; }
        public int Age { get; set; }
        public Gender Gender { get; set; }
        public string ContactInfo { get; set; }
        
        public Person(string name, int age, Gender gender, string contactInfo)
        {
            ID = nextID++;
            Name = name;
            Age = age;
            Gender = gender;
            ContactInfo = contactInfo;
        }
        
        public virtual void PrintInfo()
        {
            Console.WriteLine($"ID: {ID}, ФИО: {Name}, Пол: {Gender}, Возраст: {Age}, Контакты: {ContactInfo}");
        }
    }
    
    class Student : Person //Наследование
    {
        private List<Course> courses = new List<Course>();
        public Student(string name, int age, Gender gender, string contactInfo)
            : base(name, age, gender, contactInfo)
        {
        }
        
        public void AddCourse(Course course)
        {
            if (!courses.Contains(course)) //Contains метод C# который проверяет содержится ли определённый элемент в списке
            {
                courses.Add(course);
            }
        }
        
        public override void PrintInfo() //Полиморфизм
        {
            base.PrintInfo();
            Console.WriteLine("Роль: студент");
        }
        
        public void ShowCourses()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("Студент пока не записан на курсы.");
                return;
            }
            foreach (Course course in courses)
            {
                Console.WriteLine($"ID курса: {course.ID}, Название: {course.Name}");
            }
        }
    }
    
    class Teacher : Person
    {
        private List<Course> courses = new List<Course>();
        public Teacher(string name, int age, Gender gender, string contactInfo)
            : base(name, age, gender, contactInfo)
        {
        }
        
        public void AddCourse(Course course)
        {
            if (!courses.Contains(course))
            {
                courses.Add(course);
            }
        }
        
        public void RemoveCourse(Course course)
        {
            courses.Remove(course);
        }
        
        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine("Роль: преподаватель");
        }
        
        public void ShowCourses()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("Преподаватель пока не ведёт курсы.");
                return;
            }
            foreach (Course course in courses)
            {
                Console.WriteLine($"ID курса: {course.ID}, Название: {course.Name}");
            }
        }
    }
    
    class Course
    {
        private static int nextID = 1;
        public int ID { get; private set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Teacher? Teacher { get; private set; }
        private List<Student> students = new List<Student>();
        
        public Course(string name, string description)
        {
            ID = nextID++;
            Name = name;
            Description = description;
        }
        
        public bool AddStudent(Student student)
        {
            if (students.Contains(student))
            {
                return false;
            }
            students.Add(student);
            student.AddCourse(this);
            return true;
        }
        
        public bool SetTeacher(Teacher teacher)
        {
            if (Teacher == teacher)
            {
                return false;
            }
            if (Teacher != null)
            {
                Teacher.RemoveCourse(this);
            }
            Teacher = teacher;
            teacher.AddCourse(this);
            return true;
        }
        
        public void ShowStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("На курсе пока нет студентов.");
                return;
            }
            foreach (Student student in students)
            {
                Console.WriteLine($"ID: {student.ID}, ФИО: {student.Name}");
            }
        }
        
        public void PrintInfo()
        {
            Console.WriteLine($"ID курса: {ID}");
            Console.WriteLine($"Название: {Name}");
            Console.WriteLine($"Описание: {Description}");
            Console.WriteLine($"Преподаватель: {(Teacher == null ? "Не назначен" : Teacher.Name)}");
        }
    }

    internal class Program
    {
        static List<Student> students = new List<Student>();
        static List<Teacher> teachers = new List<Teacher>();
        static List<Course> courses = new List<Course>();
        static bool ReadPersonData(string role, out string name, out int age, out Gender gender, out string contactInfo)
        {
            name = "";
            age = 0;
            gender = Gender.Мужской;
            contactInfo = "";
            
            Console.WriteLine($"Введите ФИО {role}:");
            name = Console.ReadLine() ?? "";
            if (name.Trim() == "")
            {
                Console.WriteLine("ФИО не может быть пустым. Попробуйте снова.");
                return false;
            }
            
            Console.WriteLine($"Введите возраст {role}:");
            if (!int.TryParse(Console.ReadLine(), out age) || age <= 0 || age > 120)
            {
                Console.WriteLine("Некорректный возраст!");
                return false;
            }
            
            Console.WriteLine($"Выберите пол {role}:");
            Console.WriteLine("1. Мужской");
            Console.WriteLine("2. Женский");
            if (!int.TryParse(Console.ReadLine(), out int genderChoice) || genderChoice < 1 || genderChoice > 2)
            {
                Console.WriteLine("Некорректный выбор пола!");
                return false;
            }
            gender = (Gender)genderChoice;
            
            Console.WriteLine($"Введите контактную информацию {role}:");
            contactInfo = Console.ReadLine() ?? "";
            
            if (contactInfo.Trim() == "")
            {
                Console.WriteLine("Контактная информация не может быть пустой!");
                return false;
            }
            return true;
        }
        
        static void AddStudent()
        {
            if (!ReadPersonData("студента", out string name, out int age, out Gender gender, out string contactInfo))
                return;
            Student newStudent = new Student(name, age, gender, contactInfo);
            students.Add(newStudent);
            Console.WriteLine($"Студент успешно добавлен. Его ID: {newStudent.ID}");
        }
        
        static void AllStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("Список студентов пуст.");
                return;
            }
            Console.WriteLine("Полный список студентов:");
            foreach (Student student in students)
            {
                PrintPersonInfo(student);
            }
        }
        
        static void PrintPersonInfo(Person person)
        {
            person.PrintInfo();
        }
        
        static void AddTeacher()
        {
            if (!ReadPersonData("преподавателя", out string name, out int age, out Gender gender, out string contactInfo))
                return;
            Teacher newTeacher = new Teacher(name, age, gender, contactInfo);
            teachers.Add(newTeacher);
            Console.WriteLine($"Преподаватель успешно добавлен. Его ID: {newTeacher.ID}");
        }
        
        static void AllTeachers()
        {
            if (teachers.Count == 0)
            {
                Console.WriteLine("Список преподавателей пуст.");
                return;
            }
            Console.WriteLine("Полный список преподавателей:");
            foreach (Teacher teacher in teachers)
            {
                PrintPersonInfo(teacher);
            }
        }
        
        static void AddCourse()
        {
            Console.WriteLine("Введите название курса:");
            string name = Console.ReadLine() ?? "";
            if (name.Trim() == "")
            {
                Console.WriteLine("Название курса не может быть пустым!");
                return;
            }
            
            Console.WriteLine("Введите описание курса:");
            string description = Console.ReadLine() ?? "";
            if (description.Trim() == "")
            {
                Console.WriteLine("Описание курса не может быть пустым!");
                return;
            }
            Course newCourse = new Course(name, description);
            
            courses.Add(newCourse);
            Console.WriteLine($"Курс успешно создан. Его ID: {newCourse.ID}");
        }
        
        static void AllCourses()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("Список курсов пуст.");
                return;
            }
            Console.WriteLine("Полный список курсов:");
            foreach (Course course in courses)
            {
                course.PrintInfo();
            }
        }
        
        static void TeacherToCourse()
        {
            Console.WriteLine("Введите ID преподавателя:");
            if (!int.TryParse(Console.ReadLine(), out int teacherID))
            {
                Console.WriteLine("Нужно ввести число!");
                return;
            }
            Teacher? teacher = teachers.FirstOrDefault(t => t.ID == teacherID);
            if (teacher == null)
            {
                Console.WriteLine("Преподаватель с таким ID не найден.");
                return;
            }
            Console.WriteLine("Введите ID курса:");
            if (!int.TryParse(Console.ReadLine(), out int courseID))
            {
                Console.WriteLine("Нужно ввести число!");
                return;
            }
            Course? course = courses.FirstOrDefault(c => c.ID == courseID);
            if (course == null)
            {
                Console.WriteLine("Курс с таким ID не найден.");
                return;
            }
            if (course.SetTeacher(teacher))
            {
                Console.WriteLine("Преподаватель успешно назначен на курс.");
            }
            else
            {
                Console.WriteLine("Этот преподаватель уже назначен на данный курс.");
            }
        }
        
        static void StudentToCourse()
        {
            Console.WriteLine("Введите ID студента:");
            if (!int.TryParse(Console.ReadLine(), out int studentID))
            {
                Console.WriteLine("Нужно ввести число!");
                return;
            }
            Student? student = students.FirstOrDefault(s => s.ID == studentID);
            if (student == null)
            {
                Console.WriteLine("Студент с таким ID не найден.");
                return;
            }
            
            Console.WriteLine("Введите ID курса:");
            if (!int.TryParse(Console.ReadLine(), out int courseID))
            {
                Console.WriteLine("Нужно ввести число!");
                return;
            }
            Course? course = courses.FirstOrDefault(c => c.ID == courseID);
            if (course == null)
            {
                Console.WriteLine("Курс с таким ID не найден.");
                return;
            }
            
            if (course.AddStudent(student))
            {
                Console.WriteLine("Студент успешно записан на курс.");
            }
            else
            {
                Console.WriteLine("Этот студент уже записан на данный курс.");
            }
        }
        
        static void StudentCourses()
        {
            Console.WriteLine("Введите ID студента:");
            if (!int.TryParse(Console.ReadLine(), out int studentID))
            {
                Console.WriteLine("Нужно ввести число!");
                return;
            }
            Student? student = students.FirstOrDefault(s => s.ID == studentID);
            if (student == null)
            {
                Console.WriteLine("Студент с таким ID не найден.");
                return;
            }
            
            Console.WriteLine($"Курсы студента {student.Name}:");
            student.ShowCourses();
        }
        
        static void CourseStudents()
        {
            Console.WriteLine("Введите ID курса:");
            if (!int.TryParse(Console.ReadLine(), out int courseID))
            {
                Console.WriteLine("Нужно ввести число!");
                return;
            }
            Course? course = courses.FirstOrDefault(c => c.ID == courseID);
            if (course == null)
            {
                Console.WriteLine("Курс с таким ID не найден.");
                return;
            }
            Console.WriteLine($"Студенты курса {course.Name}:");
            course.ShowStudents();
        }
        static void TeacherCourses()
        {
            Console.WriteLine("Введите ID преподавателя:");
            if (!int.TryParse(Console.ReadLine(), out int teacherID))
            {
                Console.WriteLine("Нужно ввести число!");
                return;
            }
            Teacher? teacher = teachers.FirstOrDefault(t => t.ID == teacherID);
            if (teacher == null)
            {
                Console.WriteLine("Преподаватель с таким ID не найден.");
                return;
            }
            Console.WriteLine($"Курсы преподавателя {teacher.Name}:");
            teacher.ShowCourses();
        }

        static void Main(string[] args)
        {
            students.Add(new Student("Кузнецов Артём Сергеевич", 18, Gender.Мужской, "art@mail.ru"));
            students.Add(new Student("Волков Максим Андреевич", 21, Gender.Мужской, "maks@mail.ru"));
            students.Add(new Student("Синявская Алиса Александровна", 17, Gender.Женский, "alisa@mail.ru"));
            
            teachers.Add(new Teacher("Васильев Дмитрий Михайлович", 35, Gender.Мужской, "dmit@mail.ru"));
            teachers.Add(new Teacher("Алексеев Пётр Николаевич", 40, Gender.Мужской, "petr@mail.ru"));
            teachers.Add(new Teacher("Кузнецова Мария Викторовна", 30, Gender.Женский, "masha@mail.ru"));
            
            courses.Add(new Course("Математика", "Изучение математики"));
            courses.Add(new Course("Физика", "Изучение физики"));
            courses.Add(new Course("Химия", "Изучение химии"));
            
            courses[0].SetTeacher(teachers[0]);
            courses[1].SetTeacher(teachers[1]);
            courses[2].SetTeacher(teachers[2]);
            
            while (true)
            {
                Console.WriteLine("\nСИСТЕМА УПРАВЛЕНИЯ УНИВЕРСИТЕТОМ");
                Console.WriteLine("1. Добавить студента");
                Console.WriteLine("2. Показать всех студентов");
                Console.WriteLine("3. Добавить преподавателя");
                Console.WriteLine("4. Показать всех преподавателей");
                Console.WriteLine("5. Создать курс");
                Console.WriteLine("6. Показать все курсы");
                Console.WriteLine("7. Назначить преподавателя на курс");
                Console.WriteLine("8. Записать студента на курс");
                Console.WriteLine("9. Показать курсы студента");
                Console.WriteLine("10. Показать студентов курса");
                Console.WriteLine("11. Показать курсы преподавателя");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите действие: ");
                string choice = Console.ReadLine() ?? "";
                switch (choice)
                {
                    case "1":
                        AddStudent();
                        break;
                    case "2":
                        AllStudents();
                        break;
                    case "3":
                        AddTeacher();
                        break;
                    case "4":
                        AllTeachers();
                        break;
                    case "5":
                        AddCourse();
                        break;
                    case "6":
                        AllCourses();
                        break;
                    case "7":
                        TeacherToCourse();
                        break;
                    case "8":
                        StudentToCourse();
                        break;
                    case "9":
                        StudentCourses();
                        break;
                    case "10":
                        CourseStudents();
                        break;
                    case "11":
                        TeacherCourses();
                        break;
                    case "0":
                        return; //завершает метод Main(), а вместе с ним и программу 
                    default:
                        Console.WriteLine("Такого пункта меню нет!");
                        break;
                    
                }
            }
        }
    }
}

