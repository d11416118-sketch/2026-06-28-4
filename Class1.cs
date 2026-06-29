using System;

public delegate void MyDel(int a , int b);
//這裡public可+可不+，在規定格式
public class MyMath
{
	public static string str;
	public static void Add(int a , int b)
	{
		str += "\n" + (a + b);
        //str = str + "\n" + (a + b);
        //"\n"換行類似<br>
    }
    public static void Sub(int a, int b)
    {
        str += "\n" + (a - b);
    }
    public static void Mul(int a, int b)
    {
        str += "\n" + (a * b);
    }
    public static void Div(int a, int b)
    {
        str += "\n" + (a / b);
    }
}
