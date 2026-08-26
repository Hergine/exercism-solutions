public static class Hamming
{
    public static int Distance(string firstStrand, string secondStrand)
    {
        int count =0;

        for(int i=0; i<= firstStrand.Length - 1 || i<= secondStrand.Length - 1; i++)
        {

            if(firstStrand.Length != secondStrand.Length || firstStrand[i].ToString() is null || secondStrand[i].ToString() is null )
            {
                throw new ArgumentException();
            }
            
            if(!firstStrand[i].Equals(secondStrand[i]))
            {
                count += 1;
            }
            
            
        }

        return count;
    }
}