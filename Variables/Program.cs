Console.Write("Please enter your age in years: ");
int age = Convert.ToInt32(Console.ReadLine());

int months = age * 12;
int days = age * 365;
int hours = days * 24;
long minutes = hours * 60;
long seconds = minutes * 60;

Console.WriteLine($"Your age is {months} months, {days} days, and {seconds} seconds.");