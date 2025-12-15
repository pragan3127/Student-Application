using Student_Application.Database_Access_Layer;
using Student_Application.Model;

public class Program
{
    public static void Main(string[] args)
    {
        int flag = 1;
        StudentRepository dao = new StudentRepository();

        do { 
      
                Console.WriteLine("1. Insert Student");
                Console.WriteLine("2. Update Student");
                Console.WriteLine("3. Delete Student");
                Console.WriteLine("4. Fetch All Students ");
                Console.WriteLine("5. Get Student by Id");
                Console.WriteLine("6. Exit");
                Console.WriteLine(" Enter Your Choice : ");
                string choice = Console.ReadLine();
       
        Student s;

        switch (choice)
        {
            case "1":
                s = UI("Insert");
                var insertRes = dao.AddStudent(s);
                Console.WriteLine(insertRes ? "New Student Data Added" : "Student Data Not Added");
                break;

            case "2":
                s = UI();
                var updateRes = dao.UpdateStudent(s.Id, s);
                Console.WriteLine(updateRes ? "Student Data Updated" : " Student Data Not Updated");
                break;

            case "3":
                Console.WriteLine("Enter Student Id to Delete:");
                int deletedId = int.Parse(Console.ReadLine());
                var deleteRes = dao.RemoveStudent(deletedId);
                Console.WriteLine(deleteRes ? "Student Data Deleted" : " Student Data Not Deleted");
                break;

            case "4":
                    var students = dao.GetAllStudent();
                    foreach(var stu in students)
                    {
                        Console.WriteLine($"{stu.Id} , {stu.StuName}, {stu.Marks} ");
                           
                    }
                    break;
                case "5":
                    Console.WriteLine("Enter Student Id : ");
                    int id = int.Parse(Console.ReadLine());
                    Student student = dao.GetStudentById(id);
                    if (student != null)
                    {
                        Console.WriteLine($"{student.Id}  {student.StuName}  {student.Marks}");
                    }
                    else
                    {
                        Console.WriteLine("Student Not Found");
                    }
                    break;

                    case "6":
                    flag = 1;
                    Console.WriteLine("Do you want continue the Operation");
                    break;


                case "7":
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

        } while (flag == 1);
    }
               
        
    

  

    public static Student UI(string type = "Update")
    {
        Student s = new Student();

        if (type.Equals("Update", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Enter Student Id For Updation : ");
            s.Id = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Enter Name : ");
        s.StuName = Console.ReadLine();

        Console.WriteLine("Enter Marks : ");
        s.Marks = Decimal.Parse(Console.ReadLine());

        return s;
    }
}