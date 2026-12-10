string  PatientName = "Manal";
string Test = "Hemoglobin";
string TestUnit = "g/dL";
int Age = 20;
decimal  Result = 12m;
Console.WriteLine($"Patient :  {PatientName }");	
Console.WriteLine($"Test :  {Test} ");	
Console.WriteLine($"Age :  {Age}");
Console.WriteLine($"Result :  {Result} {TestUnit}");
if (Result >= 12 && Result <= 16)
	Console.WriteLine("Normal");
else Console.WriteLine("Abnormal");