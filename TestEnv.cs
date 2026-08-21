using System;
using System.Threading;

using TuiTools;

public class TestEnv
{
    public Task Run()
    {
        List<string> foo = ["thingy", "aasdsad", "rahhh", "It fucking works!!!"];
        ItemList itemList = new ItemList(foo);

        while (true)
        {
            itemList.Update();

            Thread.Sleep(10);
        }
    }
}