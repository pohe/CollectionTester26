// See https://aka.ms/new-console-template for more information

class SorterOmvendt : IComparer<int>
{
    public int Compare(int x, int y)
    {
        if (y > x)
            return 1;
        else if (x > y)
            return -1;
        else
        {
            return 0;
        }
    }
}