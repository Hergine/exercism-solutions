public static class TwoFer
{
    // In order to get the tests running, first you need to make sure the Speak method 
    // can be called both without any arguments and also by passing one string argument.
    
    
    public static string Speak(/*Use of default paramete*/ string name = "") => name == ""? $"One for you, one for me." : $"One for {name}, one for me.";
}