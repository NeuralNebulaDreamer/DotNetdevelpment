namespace CsharpBasicConcepts.Functions;

public class Methods
{
    void add(int a, int b)
    {
        Console.WriteLine(a + b);
    }
    
   int sum(int a, int b)
    {
        return a + b;
    }
   static string NamePrint(string name)
   {
       string name1 = name;
       string janam = $"this is your {name1}";
       return  janam;
   }
}