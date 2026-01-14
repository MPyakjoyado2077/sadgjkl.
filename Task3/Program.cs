string a=Console.ReadLine();
int b=Convert.ToInt32(Console.ReadLine());
string c=Console.ReadLine();
Author author1 = new Author (a,b,c);
System.Console.WriteLine( author1.GetName());
System.Console.WriteLine( author1.GetAge());
System.Console.WriteLine( author1.GetNationality());
author1.Introduce();
author1.CelebrateBirthday();

