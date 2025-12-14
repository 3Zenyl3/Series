public static class Series
{
    
    public static string[] Slices(string numbers, int sliceLength)
    {
        if (sliceLength>numbers.Length|| sliceLength<=0)
        {
            throw new ArgumentException();
        }
        int count = numbers.Length - sliceLength + 1;
        int k = 0;
        string[] res = new string[count];
        for (int i = 0; i < count; i++)
        {
            res[i] = numbers.Substring(i, sliceLength);
        }
        return res;
    }

}
