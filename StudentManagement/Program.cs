using StudentManagement.StudentClass;


int id;
string name;
string gender;
string email;
string phone;
string department;
string address;
string fatherName;
string shift;
List<Student> studentsList=new List<Student>();




//for (int i = 0; i < 2; i++)

//{


//    Console.WriteLine("Enter Student ID:");
//    id = Convert.ToInt32(Console.ReadLine());
//    Console.WriteLine("Enter Student Name:");
//    name = Console.ReadLine();
//    Console.WriteLine("Enter Student Gender :");
//    gender = Console.ReadLine();
//    Console.WriteLine("Enter Student Email:");
//    email = Console.ReadLine();
//    Console.WriteLine("Enter Student Phone:");
//    phone = Console.ReadLine();
//    Console.WriteLine("Enter Student Department:");
//    department = Console.ReadLine();
//    Console.WriteLine("Enter Student Address:");
//    address = Console.ReadLine();
//    Console.WriteLine("Enter Student Father Name:");
//    fatherName = Console.ReadLine();
//    Console.WriteLine("Enter Student Shift:");
//    shift = Console.ReadLine();

//    Student student = new Student();
//    student.id = id;
//    student.name = name;
//    student.gender = gender;
//    student.email = email;
//    student.phone = phone;
//    student.department = department;
//    student.address = address;
//    student.fatherName = fatherName;
//    student.shift = shift;



//    studentsList.Add(student);


//}

int choice;
do 
{
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. View Students");
    Console.WriteLine("3. Search Student by id");
    Console.WriteLine("4. Exit");
    Console.Write("Enter your choice:");
    choice = Convert.ToInt32(Console.ReadLine());
    switch (choice)
    {
        case 1:
            // Code to add student
            Console.WriteLine("Enter Student ID:");
            id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Student Name:");
            name = Console.ReadLine();
            Console.WriteLine("Enter Student Gender :");
            gender = Console.ReadLine();
            Console.WriteLine("Enter Student Email:");
            email = Console.ReadLine();
            Console.WriteLine("Enter Student Phone:");
            phone = Console.ReadLine();
            Console.WriteLine("Enter Student Department:");
            department = Console.ReadLine();
            Console.WriteLine("Enter Student Address:");
            address = Console.ReadLine();
            Console.WriteLine("Enter Student Father Name:");
            fatherName = Console.ReadLine();
            Console.WriteLine("Enter Student Shift:");
            shift = Console.ReadLine();

            Student student = new Student();
            student.id = id;
            student.name = name;
            student.gender = gender;
            student.email = email;
            student.phone = phone;
            student.department = department;
            student.address = address;
            student.fatherName = fatherName;
            student.shift = shift;



            studentsList.Add(student);
            break;
        case 2:
            //Code to view students
            foreach (var st in studentsList)
            {
                Console.WriteLine($"Student ID : {st.id}");
                Console.WriteLine($"Student Name: {st.name}");
                Console.WriteLine($"Student Email : {st.email}");
                Console.WriteLine($"Student Phone : {st.phone}");
                Console.WriteLine($"Student Department : {st.department}");
                Console.WriteLine($"Student Address : {st.address}");
                Console.WriteLine($"Student Father : {st.fatherName}");
                Console.WriteLine($"Student Shift : {st.shift}");
            }


            break;
        case 3:
            // SEARCH BY ID
            Console.Write("Enter Student Id: ");
            int searchId = Convert.ToInt32(Console.ReadLine());
            foreach (var st in studentsList)
            {
                if (searchId == st.id)
                {
                    Console.WriteLine($"Student Name: {st.name}");
                    Console.WriteLine($"Student Email : {st.email}");
                    Console.WriteLine($"Student Phone : {st.phone}");
                    Console.WriteLine($"Student Department : {st.department}");
                    Console.WriteLine($"Student Address : {st.address}");
                    Console.WriteLine($"Student Father : {st.fatherName}");
                    Console.WriteLine($"Student Shift : {st.shift}");
                }
                else
                {
                    Console.WriteLine("No students available.");
                }
            }
            break;
        case 4:
                Console.WriteLine("Exiting the program.");
            break;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
} while (choice != 4);


