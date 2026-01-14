System.Console.WriteLine("Enter country name : ");
string a = Console.ReadLine();
System.Console.WriteLine("Enter capital : ");
string b = Console.ReadLine();
System.Console.WriteLine("Enter population : ");
int c = Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine("Enter offical language : ");
string d = Console.ReadLine();
Country country = new Country(a , b , c , d);

System.Console.WriteLine();
System.Console.WriteLine($"Country Name : {country.GetCountry()}");
System.Console.WriteLine($"Country Capital : {country.GetCaptial()}");
System.Console.WriteLine($"Country Population : {country.GetPopulation()}");
System.Console.WriteLine($"Country Offical Language : {country.GetOfficalLanguage()}");
