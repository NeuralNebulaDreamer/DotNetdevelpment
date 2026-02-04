namespace CsharpBasicConcepts;

public class Conditions
{
    void IfElsemethod()
    {
        int age = 18;
        if (age >= 18)
        {
            Console.WriteLine($"person is adult");
        }
        else
        {
            Console.WriteLine($"person is  minor");
        }
        
        
    }

    void SwitchMethod()
    {
        int day = 2;

        switch (day)
        {
            case 1:
                Console.WriteLine($"Monday");
                break;
            case 2:
                Console.WriteLine($"Tuesday");
                break;
            case 3: 
                Console.WriteLine($"Wednesday");
                break;
            default:
                Console.WriteLine($"unknown");
                break;
        }
    }
}