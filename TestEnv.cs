using System;

using System.IO;

public class TestEnv
{
    public void Run()
    {
        DirectoryInfo dirInfo = new DirectoryInfo(Directory.GetCurrentDirectory());
        FileSystemInfo[] infos = dirInfo.GetFileSystemInfos();

        for (int i = 0; i < infos.Length; i++)
        {
            System.Console.WriteLine(infos[i].Name);
        }
    }
}