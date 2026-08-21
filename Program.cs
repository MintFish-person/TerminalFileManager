Console.Clear();

System.Console.WriteLine("(T) for test env  | (M) for main");

System.Console.Write("> ");
switch (Console.ReadKey(true).Key)
{
    case ConsoleKey.T:
        TestEnv testEnv = new TestEnv();
        testEnv.Run();

        break;
    case ConsoleKey.M:
        Main main = new Main();
        main.Run();

        break;
}
