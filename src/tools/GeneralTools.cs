public static class GeneralTools
{
    public static List<T> ArrayToList<T>(T[] array)
    {
        List<T> returnedList = [];

        for (int i = 0; i < array.Length; i++)
        {
            returnedList.Add(array[i]);
        }
        return returnedList;
    } 
}