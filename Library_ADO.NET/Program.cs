// See https://aka.ms/new-console-template for more information
using Library_ADO.NET;

Console.WriteLine("Hello, World!");

Services s = new Services();

string connection = "Data Source=DESKTOP-SB7LOQ2;Initial Catalog=LibraryDB;Integrated Security=TrueData Source=DESKTOP-SB7LOQ2;Initial Catalog=LibraryDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;";
//int rows = 0;
//bool flag = true;
//while (flag)
//{
//    rows += s.InsertData(connection);
//    Console.WriteLine("continue? (y/n)");
//    string? c =Console.ReadLine();
//    if(c == "n")
//        flag = false;
//}

s.PrintData(connection);
