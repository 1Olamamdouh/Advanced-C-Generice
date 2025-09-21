using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvancedC_.Example01
{
    internal static class Helper<T>
    {

        //Generics type هي نوع عام (Generic type)
        //Generics type هو نوع متغير (Variable type)



        //if you use generics type on methods level 
        //compiler can automatically detect type of t in compilation time based on passed parameters 

        // لو استخدمت النوع العام (Generics type) على مستوى الدوال
        // الكومبايلر يقدر يحدد نوع T تلقائيًا وقت الـ Compilation 
        // بناءً على البراميترز اللي اتبعتت


        //اقدر اعرف الـGenerics type في الدالة باستخدام <T> وعلي مستوي الاكلاس باستخدام <T> Class
        // اني اجنب اسم الكلاس واقوله كل الكلاس من نوع T هكذا Helper<T>

        #region just for example before using generics
        //public static void Swap(ref int x, ref int y)
        //{

        //    //swapping using and variables [Temp]
        //    //الكود ده هيشتغل مع int

        //    int temp = x;
        //    x = y;
        //    y = temp;
        //}

        //public static void Swap(ref decimal x, ref decimal y)
        //{

        //    //swapping using and variables [Temp]
        //    //الكود ده هيشتغل مع decimal

        //    decimal temp = x;
        //    x = y;
        //    y = temp;
        //}

        //public static void Swap(ref Point x, ref Point y)
        //{

        //    //swapping using and variables [Temp]
        //    //الكود ده هيشتغل مع Point

        //    Point temp = x;
        //    x = y;
        //    y = temp;
        //}
        #endregion

        #region using Methods generics
        //public static void Swap<T>(ref T x, ref T y)
        //{
        //    //swapping using and variables [Temp]
        //    //الكود ده هيشتغل مع اي نوع من البيانات
        //    // طالما ان النوع T هو نوع عام (Generics type)   

        //    T temp = x;
        //    x = y;
        //    y = temp;
        //}
        #endregion

        #region eample of using generics on string and int 
        //public static void print<T>(T iteam)
        //{

        //    Console.WriteLine(iteam);

        //}
        #endregion

        #region LearnSearch
        public static void Swap<T>(ref T x, ref T y)
        {
            T temp = x;
            x = y;
            y = temp;
        }

        //        #region using generics for searching for int
        //        public static int LinearSearch(int[] arr, int value)
        //        {
        //            // Linear Search Algorithm
        //            // البحث الخطي هو خوارزمية بسيطة للبحث عن عنصر في مصفوفة
        //            // تقوم بالتحقق من كل عنصر في المصفوفة حتى تجد العنصر المطلوب أو تنتهي من المصفوفة
        //            if (arr is not null && arr.Length > 0)
        //            {
        //                for (int i = 0; i < arr.Length; i++)
        //                {
        //                    if (arr[i] == value)
        //                    {
        //                        return i; // Return the index of the found element
        //                    }
        //                }
        //            }
        //            return -1; // Return -1 if the element is not found
        //        }
        //            #endregion

        //        #region using generics for searching for string

        //        public static int LinearSearch(string[]arr, string value)
        //        {
        //            // Linear Search Algorithm
        //            // البحث الخطي هو خوارزمية بسيطة للبحث عن عنصر في مصفوفة
        //            // تقوم بالتحقق من كل عنصر في المصفوفة حتى تجد العنصر المطلوب أو تنتهي من المصفوفة
        //           if(arr is not null && arr.Length > 0)
        //            {
        //                for (int i = 0; i < arr.Length; i++)
        //                {
        //                    if (arr[i] == value)
        //                    {
        //                        return i; // Return the index of the found element
        //                    }
        //                }
        //            }
        //            return -1; // Return -1 if the element is not found
        //        }

        //        #endregion


        #region Array of point 
        public static int LinearSearch(T[]? arr, T value)

        {
            if (arr is not null && arr.Length > 0)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    //Operator '==' cannot be applied to operands of type 'type' and 'type'
                    //Not All Types contains '==' operator such as user defined types Structs or Classes
                    if (arr[i] == value)
                    {
                        return i; // Return the index of the found element
                    }
                }
            }
            return -1; // Return -1 if the element is not found
        }


        #endregion
        
        
        
        #endregion



    }
}