using System;

public static class InputHandler 
{
    // NOTE: Make it so the input key isn't hard coded
    public static int GetDirection()
    {
        if (GetKey(ConsoleKey.UpArrow))
        {
            return -1;                
        }
        else if (GetKey(ConsoleKey.DownArrow))
        {
            return 1;                
        }
        else
        {
            return 0;
        }
    } 

    public static bool GetKey(ConsoleKey key)
    {
            return Console.ReadKey().Key == key;
    }
}