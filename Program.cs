using System;
using System.Reflection;

namespace sessionadvncedc_
{
    // public delegate int stringFunctionDelegate(string str);
    //public delegate void stringFunctionDelegate2(int[]a);
    public delegate bool CompareDelegate<T1>(T1 x, T1 y);
    class PubleSort<T>
    {
        public static void funcPubleSort(T[] a, CompareDelegate<T> compare)
        {
            if (a != null)
            {
                for (int i = 0; i < a.Length; i++)
                {
                    for (int j = 0; j < a.Length - i - 1; j++)
                    {
                        if (compare.Invoke(a[j], a[j + 1]))
                        {
                            (a[j], a[j + 1]) = (a[j + 1], a[j]);


                        }
                    }
                }
            }




        }


    }

    class stringFunctions
    {
        public static int getCountOfUpperCase(string name)
        {
            int count = 0;
            if (name != null)
            {
                for (int i = 0; i < name.Length; i++)
                {
                    if (char.IsUpper(name[i]))
                    {
                        count++;
                    }
                }
            }
            return count;
        }
    }
    class compare
    {
        public static bool sortSTRGreterThan(string x, string y)
        {
            return x?.Length <y?.Length;
        } // sort Ascending > 
        public static bool sortSTRLessThan(string x, string y) { return x?.Length > y?.Length; }
        public static bool Asc(int x, int y)
        {
            return x > y;
        }
        public static bool Desc(int x, int y)
        {
            return x < y;
        }
    }
    internal class Program
    {

        static void Main(string[] args)
        {
            int[] a = { 10, 2, 5, 90 };
            CompareDelegate<int> de = compare.Desc;
            PubleSort<int>.funcPubleSort(a, de);
            foreach (int x in a) Console.WriteLine( x);

            //bool res = compare.Asc(1, 2);
            //Console.WriteLine(res);
            ///هنتكلم عن Delegate 
            ///on  :pointer function
            /// Event-driving programing
            /// delegate about class and complier turn into class
            /// 🎯 يعني إيه Delegate في C#؟
            #region
            ///  Delegate = Pointer to Function

            //يعني متغيّر تقدر تخزّن جواه عنوان دالة…
            ///  وبعدين تقدر تنفّذ الدالة دي من خلال المتغيّر د.

            ////     string name = "MohamedFCouad";
            ////int res= stringFunctions.getCountOfUpperCase(name);
            ////     Console.WriteLine(res);
            //stringFunctionDelegate del;
            //del = stringFunctions.getCountOfUpperCase;
            //Console.WriteLine(del);
            //Console.WriteLine(del.Invoke("MOHamed"));

            ////int[] b = { 10, 59, 1, 5 };
            //stringFunctionDelegate2 del2;
            //del2 = PubleSort.funcPubleSort;
            //del2.Invoke(b,);
            //PubleSort.funcPubleSort(b);
            ////    PubleSort.funcPubleSort(b, Asc);
            ////    foreach (int i in b)
            ////    {
            ////        Console.WriteLine(i);
            ////    }


            ////}
            ///
            #endregion
            string[] names = { "mohamed", "ahmed", "islamfouad" };
            CompareDelegate<string> del = compare.sortSTRLessThan;
            CompareDelegate<string> del3 = compare.sortSTRGreterThan;
            //CompareDelegate<int> del5 = compare.sortSTRGreterThan;



            PubleSort<string>.funcPubleSort(names, del3);
            foreach (string name in names) {
                Console.WriteLine(name);
            }

        }

    }
}

      
