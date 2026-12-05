public static class TwoFer
{
    // In order to get the tests running, first you need to make sure the Speak method 
    // can be called both without any arguments and also by passing one string argument.
    
    //If I don't know the person name
    public static string Speak() => $"One for you, one for me.";

    //If I know the person name, I pass it as the method parameter
    public static string Speak(string name) => $"One for {name}, one for me.";
    
}