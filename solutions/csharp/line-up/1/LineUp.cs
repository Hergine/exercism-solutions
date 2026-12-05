public static class LineUp
{
    /*Rules:

    - Numbers ending in 1 (unless ending in 11) → `"st"`
    - Numbers ending in 2 (unless ending in 12) → `"nd"`
    - Numbers ending in 3 (unless ending in 13) → `"rd"`
    - All other numbers → `"th"`
    */
    public static string Format(string name, int number)
    {
        //Convert number to string
        string number_s = number.ToString();

        //number ending with 1
        if (!number_s.EndsWith("11") && number_s.EndsWith("1"))
        {
            return $"{name}, you are the {number}st customer we serve today. Thank you!";
        }

        //number ending with 2
        else if (!number_s.EndsWith ("12") && number_s.EndsWith("2"))
        {
            return $"{name}, you are the {number}nd customer we serve today. Thank you!";
        }

        //number ending with 3
        else if (!number_s.EndsWith ("13") && number_s.EndsWith("3"))
        {
            return $"{name}, you are the {number}rd customer we serve today. Thank you!";
        }

        else
        {
            return $"{name}, you are the {number}th customer we serve today. Thank you!";
        }
        
    }
}

