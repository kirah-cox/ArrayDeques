namespace ArrayDeques;

public class UnitTest1
{
    ArrayDeque list = new ArrayDeque();

    [Fact]
    public void TestGetLength()
    {
        Assert.Equal(0, list.GetLength());
    }

    [Fact]
    public void TestPushingToBack()
    {
        list.PushToBack(5);
        list.PushToBack(3);
        Assert.Equal(2, list.GetLength());
    }

    [Fact]
    public void TestGettingNumberAtBackOfList()
    {
        list.PushToBack(5);
        Assert.Equal(5, list.GetBackNumber());
        list.PushToBack(7);
        Assert.Equal(7, list.GetBackNumber());
    }

    [Fact]
    public void TestPoppingOffBack()
    {
        list.PushToBack(5);
        list.PushToBack(7);
        list.PopOffBack();
        Assert.Equal(5, list.GetBackNumber());
    }

    [Fact]
    public void TestPushingToFront()
    {
        list.PushToFront(5);
        list.PushToFront(3);
        Assert.Equal(2, list.GetLength());
    }

    [Fact]
    public void TestGettingNumberAtFrontOfList()
    {
        list.PushToFront(5);
        Assert.Equal(5, list.GetFrontNumber());
        list.PushToFront(7);
        Assert.Equal(7, list.GetFrontNumber());
    }

    [Fact]
    public void TestPoppingOffFront()
    {
        list.PushToFront(5);
        list.PushToFront(7);
        list.PopOffFront();
        Assert.Equal(5, list.GetFrontNumber());
    }
}

public class ArrayDeque
{
    public int[] arrayAllocated { get; set; }
    public int numbersUsed { get; set; }
    public int indexOfStartOfList { get; set; }

    public ArrayDeque(int allocatedAmount = 5)
    {
        arrayAllocated = new int[allocatedAmount];
        numbersUsed = 0;
        indexOfStartOfList = 0;
    }

    public int GetLength()
    {
        return numbersUsed;
    }

    public void Reallocate()
    {
        int currentLength = arrayAllocated.Length;
        int newLength = currentLength <= 0 ? 1 : currentLength * 2;
        int[] doubledAllocatedArray = new int[newLength];
        for (int index = 0; index <= numbersUsed; index++)
        {
            int startingIndex = (index + indexOfStartOfList) % currentLength;
            doubledAllocatedArray[index] = arrayAllocated[startingIndex];
        }
        arrayAllocated = doubledAllocatedArray;
    }

    public void PushToBack(int numberToAdd)
    {
        if (numbersUsed == arrayAllocated.Length)
        {
            Reallocate();
        }

        if (numbersUsed == 0)
        {
            arrayAllocated[0] = numberToAdd;
            numbersUsed++;
            return;
        }

        arrayAllocated[(indexOfStartOfList + numbersUsed) % arrayAllocated.Length] = numberToAdd;
        numbersUsed++;
    }

    public int GetBackNumber()
    {
        return arrayAllocated[(indexOfStartOfList + numbersUsed - 1) % arrayAllocated.Length];
    }

    public void PopOffBack()
    {
        numbersUsed--;
    }

    public void PushToFront(int numberToAdd)
    {
        if (numbersUsed == arrayAllocated.Length)
        {
            Reallocate();
        }

        if (numbersUsed == 0)
        {
            arrayAllocated[0] = numberToAdd;
            numbersUsed++;
            return;
        }

        indexOfStartOfList = indexOfStartOfList - 1 < 0 ? arrayAllocated.Length - 1 : indexOfStartOfList - 1;
        arrayAllocated[indexOfStartOfList] = numberToAdd;
        numbersUsed++;
    }

    public int GetFrontNumber()
    {
        return arrayAllocated[indexOfStartOfList];
    }

    public void PopOffFront()
    {
        indexOfStartOfList = (indexOfStartOfList + 1) % arrayAllocated.Length;
        numbersUsed--;
    }
}