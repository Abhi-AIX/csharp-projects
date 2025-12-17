public class BugDetectedException : Exception
{
    public BugDetectedException(string message) : base(message)
    {
        /*
        [ You: Create BugDetectedException ]
        |
        |--> message: "Crash Detected!"
        |
        V
[ Custom Class ]  --passes message-->  [ Exception Base Class ]
                                      |
                                      --> .Message = "Crash Detected!"

        */

    }
}