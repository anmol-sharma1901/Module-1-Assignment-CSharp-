// See https://aka.ms/new-console-template for more information
using ConsoleApp2;
using ConsoleApp2.AreaCalculator;
using ConsoleApp2.Bank;
using ConsoleApp2.BankAcount;
using ConsoleApp2.Bill;
using ConsoleApp2.Calculator;
using ConsoleApp2.Cricket;
using ConsoleApp2.DataHiding;
using ConsoleApp2.DictionaryExample;
using ConsoleApp2.Employee;
using ConsoleApp2.Factorial_Number;
using ConsoleApp2.Inheritance;
using ConsoleApp2.Interface;
using ConsoleApp2.Multilevel;
using ConsoleApp2.Multilevel_Inheritance;
using ConsoleApp2.PartialExample;
using ConsoleApp2.PreventInstantiation;
using ConsoleApp2.PrivateVariableAcces;
using ConsoleApp2.RandomNumber;
using ConsoleApp2.Replace_Word;
using ConsoleApp2.Static_Mthod;
using ConsoleApp2.StringExample;
using ConsoleApp2.Student_Marks;
using System.Runtime.CompilerServices;

// *Question 1 To 8
Module1.ImplicitExplicit();
Module1.SortString();
Module1.Series();
Module1.Pattern1();
Module1.Pattern2();
Module1.Pattern3();
Module1.Pattern4();
Module1.Pattern5();


// * Calling Function  of A child class

Child.Display();


// *Student Marks

Student student = new Student();
student.GetMarks();      // Input marks
student.DisplayResults(); // Display sum and average

// *Factorial Number 

Factorial.FactorialOfNumber();

// *Calculator

Calculator.PerformOperations();


// *Area Calculator

AreaCalculator calc = new AreaCalculator();

Console.WriteLine("Calculate Circle Area:");
calc.Area();              // Calls circle area

Console.WriteLine("\nCalculate Rectangle Area:");
calc.Area(0);             // Calls rectangle area

Console.WriteLine("\nCalculate Triangle Area:");
calc.Area(0.0, 0.0);

// *Data Hiding

//Age showage = new Age();
//showage.ShowAge();

//Replace Word  in a String 

//ReplaceWord word=new ReplaceWord();
//word.Replace();

//Static Method
//StaticMethod.Hello();


// *Multilevel Inheritence

//Dog myDog = new Dog();
//myDog.Eat(); 
//myDog.Walk();  
//myDog.Bark();

// *Employee

//EmployeeManager manager = new EmployeeManager();
//manager.InputDetails();
//manager.ShowHighestSalary();
//Console.ReadLine();

// *Cricket

//Batsman b = new Batsman();
//b.InputData();
//b.CalculateAverage();
//b.DisplayData();

//Console.ReadLine();

// *Inheritance

//Console.WriteLine("---- Student Details ----");
//Students s = new Students();
//s.ReadStudentData();
//s.DisplayStudentData();

//Console.WriteLine("\n---- Teacher Details ----");
//Teacher t = new Teacher();
//t.ReadTeacherData();
//t.DisplayTeacherData();
//Console.ReadLine();

// *Multilevel

//Result r = new Result();
//r.ReadMarks();
//r.CalculateTotal();
//r.DisplayResult();
//Console.ReadLine();

// *Private Variable Access

//Class1 p = new Class1();
//p.SetData("Anmol", 22);
//p.GetData();

//*Partial Class

//Part1 p = new Part1();
//p.SetName("Anmol");
//p.SetAge(22);
//p.Display();

// *Bank

//SavingAccount sa = new SavingAccount();
//sa.ReadAccountData();
//sa.CalculateInterest();
//sa.Withdraw(500);
//sa.DisplaySavingAccount();

//// Current Account
//CurrentAccount ca = new CurrentAccount();
//ca.ReadAccountData();
//ca.CheckMinimumBalance();
//ca.DisplayCurrentAccount();

// *BankAccount

//Console.WriteLine("---- Saving Account ----");
//SavingAcc sa = new SavingAcc();
//sa.ReadAccountDetails();
//sa.Deposit(1000);
//sa.AddInterest();
//sa.Withdraw(500);
//sa.ShowBalance();

//Console.WriteLine("\n---- Current Account ----");
//CurrentAcc ca = new CurrentAcc();
//ca.ReadAccountDetails();
//ca.Deposit(500);
//ca.Withdraw(2000);
//ca.ShowBalance();
//Console.ReadLine();

// *Strig Example
//StringUtility.ReplaceCharAndExplain();

// *Interface
//IShape obj = new Rectangle();
//obj.GetData();
//obj.CalculateArea();
//obj.DisplayArea();

// * NUmbers
//SortNumbers obj = new SortNumbers();
//obj.GenerateNumbers();   
//obj.ShowAscending();

// *Prevent Instatiation
//Utility.ShowMessage(); 
//Console.ReadLine();

// * Bill
//ProductOrderService service = new ProductOrderService();
//service.InitializeProducts();
//service.DisplayProducts();
//service.PlaceOrder();

// *Dictionary Example
StudentDictionaryService service = new StudentDictionaryService();
service.AddStudents();
service.DisplayStudents();
