namespace CsharpBasicConcepts;

public class Loops
{
    void forloops()
    {
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine($"Hello {i}!");
        }
    }

    void WhileLoop()
    {
        int i = 4;
        while (i <4)
        {
            Console.WriteLine($"Hello {i}!");
            i++;
        }
        
    }

    void foreachloops()
    {
        int[] number = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10};

        foreach (int i in number)
        {
            Console.WriteLine(i);
        }
    }

    void dowhileloops()
    {
        int i = 5;
        do
        {
            Console.WriteLine($"Hello World!{i}");
            i++;
        } while (i < 5);

    }
    
}