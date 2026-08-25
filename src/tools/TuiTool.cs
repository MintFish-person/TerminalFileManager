namespace TuiTools
{
    public class TuiComp
    {
        public virtual void Update(ref bool isRunning, ref string currDirectory)
        {
            // Gets overriden
        }
    }
    public class ItemList : TuiComp
    {
        public FileSystemInfo[] Items { get; set; } = [];
    
        public int focusedItem = 0;
        List<int> selectedItems = [];

        public override void Update(ref bool isRunning, ref string currDirectory)
        {
            DisplayList();

            if (focusedItem == -1)
            {
                focusedItem = Items.Length ;
            }
            else if (focusedItem > Items.Length ) 
            {
                focusedItem = 0; 
            }
            else
            {
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.K:
                        focusedItem -= 1;
                        break;
                    case ConsoleKey.J:
                        focusedItem += 1;
                        break;
                    case ConsoleKey.H:
                        FileManager.JumpBack(ref currDirectory);
                        break;
                    case ConsoleKey.L:
                        if (!File.Exists(Items[focusedItem].Name))
                        {
                            currDirectory += "/" + Items[focusedItem].Name;
                        }
                        break;
                    case ConsoleKey.D:
                        if (selectedItems.Any())
                        {
                            FileManager.DisplayDeletePrompt(selectedItems, Items);
                        }
                        break;
                    case ConsoleKey.Q:
                        isRunning = false;
                        break;
                    case ConsoleKey.M:
                        System.Console.Write(": ");

                        String usrInput = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(usrInput))
                        {
                            File.Create(usrInput);
                        }
                        break;
                    case ConsoleKey.Spacebar:
                        if (!selectedItems.Contains(focusedItem))
                        {
                            selectedItems.Add(focusedItem);
                        }
                        else
                        {
                            selectedItems.Remove(focusedItem);
                        }

                        break;
                }
            }
        }
        private void DisplayList()
        {
            for (int i = 0; i < Items.Count(); i++)
            {
                if (!Items[i].Name.StartsWith('.'))
                {
                    string icon = FormattingTools.GetIcon(Items, i);
                    FormattingTools.TextHighlight (
                        Items, 
                        selectedItems, 
                        icon, 
                        i, 
                        focusedItem
                    );
                }
            }   
        }
    }
}