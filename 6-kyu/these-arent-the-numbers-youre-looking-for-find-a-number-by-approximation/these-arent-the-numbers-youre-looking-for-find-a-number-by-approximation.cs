using System;
​
public class Kata
{
  public static double FindNumber(Func<double,int> compare)
  {
    double left = 0;
    double right = 100;
    while (right - left > 0.00002)
    {
      double mid = (left + right) / 2;
      int res = compare(mid);
      if (res == 0)
        return mid;
      else if (res == -1)
        left = mid;
      else
        right = mid;
    }
    return (left + right) / 2;
  }
}