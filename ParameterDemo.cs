namespace Week4Workshop
{
    public class ParameterDemo
    {
        //ref
        public void Increase(ref int number)
        {
            number += 10;
        }

        //out
        public void GetFullName(out string fullName)
        {
            fullName = "Ujwal Gurung";
        }

        //params
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int n in numbers)

            {
                sum += n;
            }
            return sum;
        }
    }
}