namespace _4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDel hander = new MyDel(MyMath.Add);
            
            hander += new MyDel(MyMath.Sub);
            hander += new MyDel(MyMath.Mul);
            hander += new MyDel(MyMath.Div);

            MyMath.str = "委派1:";
            //創造一張紙委派1
            hander(20, 30);
            Console.WriteLine(MyMath.str);
            //用(20,30)去算，把解果都寫在紙上，在一次印出來
            MyMath.str = "委派2:";
            hander -= new MyDel(MyMath.Add);
            hander -= new MyDel(MyMath.Sub);
            //創造新紙委派2
            hander(15, 14);
            Console.WriteLine(MyMath.str);
        }
    }
}
