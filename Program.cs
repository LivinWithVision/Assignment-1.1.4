
// 1.1.4.1

// Let's create a Structure and see how badly I muck it up - seems it should run, no red squiggles
//public struct Point
//{
//    //Create two data members, X and Y
    
//    public int X;
//    public int Y;

//}

//class Program  //only has the red squigles when the second code block is uncommented, runs as expected when the other is commented out
//{
//    // really not sure why this is what it is but it's what Geeks says to put here...
//    static void Main(string[] args)
//    {
//        // declare P1
//        Point P1;


//        //declare P1's data
//        P1.X = 10;
//        P1.Y = 10;


//        //declare P2
//        Point P2;


//        //declare P2's data
//        P2.X = 10;
//        P2.Y = 10;

//        //Display the values of P1 and P2 on the console
//        Console.WriteLine($"P1: X = {P1.X}, Y = {P1.Y}");
//        Console.WriteLine($"P2: X = {P2.X}, Y = {P2.Y}");

//        if (P1.X > P2.X)
//        {
//            Console.WriteLine("P2 is to the left of P1");
//        }
//        else if (P1.X == P2.X)
//        {
//            Console.WriteLine("P1 and P2 are on the same axis");
//        }
//        else
//        {
//            Console.WriteLine("P2 is to the right of P1");
//        }
//    }
//}

// Copied the above code into GPT, here's what it spit out as a better way to write it.

/*
public struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Point p1 = new Point(10, 10);
        Point p2 = new Point(20, 10);

        Console.WriteLine($"P1: X = {p1.X}, Y = {p1.Y}");
        Console.WriteLine($"P2: X = {p2.X}, Y = {p2.Y}");

        if (p2.X < p1.X)
        {
            Console.WriteLine("P2 is to the left of P1");
        }
        else if (p2.X == p1.X)
        {
            Console.WriteLine("P1 and P2 are on the same axis");
        }
        else
        {
            Console.WriteLine("P2 is to the right of P1");
        }
    }
}
*/

// 1.1.4.2 Write a class "Student" with private data members: StudentID (int), Student FName (string), Student LName (string), Student Grade (char), and public properties for each data member. 
// Instantiate the class and assign data to properties. 
//Display the data back on the console.



//var studentOne = new Student()
//{
//    StudentId = 1,
//    StudentFName = "John",
//    StudentLName = "Doe",
//    StudentGrade = 'A',
//};

//Console.Write($"studentOne: {studentOne.StudentId}, {studentOne.StudentFName}, {studentOne.StudentLName}, {studentOne.StudentGrade}");


//public class Student
//{
//    public int StudentId;

//    public string StudentFName;

//    public string StudentLName;

//    public char StudentGrade;

//}

  //This was my original code block which would not work. Wasn't initializing correctly.
var studentOne = new Student();  //The curly brackets so not initialize the object, only define a new scope.
{
    int StudentId = 1;
    string StudentFName = "John";
    string StudentLName = "Doe";
    char StudentGrade = 'A';
}

Console.Write($"studentOne: {studentOne.StudentId}, {studentOne.StudentFName}, {studentOne.StudentLName}, {studentOne.StudentGrade}");


public class Student
{
    public int StudentId;

    public string StudentFName;

    public string StudentLName;

    public char StudentGrade;

}


//How ChatGPT wrote it
/*

var studentOne = new Student(1, "John", "Doe", 'A');

Console.Write($"studentOne: {studentOne.StudentId}, {studentOne.StudentFName}, {studentOne.StudentLName}, {studentOne.StudentGrade}");

public class Student
{
    public int StudentId { get; set; }
    public string StudentFName { get; set; }
    public string StudentLName { get; set; }
    public char StudentGrade { get; set; }

    public Student(int id, string firstName, string lastName, char grade)
    {
        StudentId = id;
        StudentFName = firstName;
        StudentLName = lastName;
        StudentGrade = grade;
    }
}

*/