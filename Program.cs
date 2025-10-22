using System;

namespace LeetCode_3274
{
    internal class Program
    {
        public class solution
        {
            static bool CheckTwoChessboards(string coordinate1, string coordinate2)
            {
                if((coordinate1[0] + coordinate1[1] % 2) == (coordinate2[0] + coordinate2[1] % 2))
                {
                    return true;
                }
                else 
                {
                    return false;
                }

                    

 
                   

            }

       



        }
    }
}
