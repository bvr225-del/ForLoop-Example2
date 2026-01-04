using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForLoop_Example2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            For Loop
For loop includes all three characteristics as initialization, condition and increment/decrement in a single line.
 
==========================================================
for loop   Syntax:-
=================
for (initialization; condition; increment(i++) or decrement(i--))
{
Statements;
}
==============================================================
 
           */
            /*
             *For loop Execution Flow.
            1.Initialization
            2.Condition.
            3.Statements.
            4.Inc or dec.
            5.Condition
            6.Statements.
            7.Inc or dec.
            8.It will repeat until condition fails and then loop will terminate(close).
 
            */
            // int for= 10;//don't use reversed keywords in variable creation .if you use any reserverd keyword as variablename it will throw compileerror.
            int a = 10;//don't create variable unnessary.without usage if you create variable it will impact on the perfomance.

            //for (initialization; condition; increment or decrement)
            //block is starts with {          }
            //(  we called this as open paranthasis
            //)  we called this as close paranthasis

            Console.WriteLine("For loop exceution  started ++");
            for (int i = 0; i <= 10; i++)
            {//curly bracket open
                Console.WriteLine("the value of i is :" + i);
            }//curly bracket close=>here for loop will be close.
            Console.WriteLine("For loop exceution  ended  ++");
            Console.WriteLine("For loop exceution started i+5");
            //= is assignment opertor it taken righthand side value and assign to left hand side variable.
            for (int i = 0; i <= 10; i = i + 5)
            {//curly bracket open
                Console.WriteLine("the value of i is :" + i);
            }//curly bracket close=>here for loop will be close.

            Console.WriteLine("For loop exceution ended i+5");

            Console.WriteLine("For loop exceution  started +2");
            for (int i = 0; i <= 10; i = i + 2)
            {//curly bracket open
                Console.WriteLine("the value of i is :" + i);
            }//curly bracket close=>here for loop will be close.
            Console.WriteLine("For loop exceution  ended  +2");

            Console.WriteLine("For loop exceution  started --");
            for (int i = 10; i >= 1; i--)
            {//curly bracket open
                Console.WriteLine("the value of i is :" + i);
            }//curly bracket close=>here for loop will be close.
            Console.WriteLine("For loop exceution  ended  --");

            Console.WriteLine("For loop exceution  started -2");
            for (int i = 10; i >= 1; i = i - 2)
            {//curly bracket open
                Console.WriteLine("the value of i is :" + i);
            }//curly bracket close=>here for loop will be close.
            Console.WriteLine("For loop exceution  ended  -2");
            Console.ReadLine();
            //i--=>i=i-1;
            //i-2=>i=i-2;
            //i++=>i=i+1;
            //i+2=>i=i+2;//this case very important..
            //note:i=i-2    and i -= 2(i=i-2) both are same .

        }
    }
}
/*  output of the above program:
  ================================
*For loop exceution  started ++
the value of i is :0
the value of i is :1
the value of i is :2
the value of i is :3
the value of i is :4
the value of i is :5
the value of i is :6
the value of i is :7
the value of i is :8
the value of i is :9
the value of i is :10
For loop exceution  ended  ++
For loop exceution started i+5
the value of i is :0
the value of i is :5
the value of i is :10
For loop exceution ended i+5
For loop exceution  started +2
the value of i is :0
the value of i is :2
the value of i is :4
the value of i is :6
the value of i is :8
the value of i is :10
For loop exceution  ended  +2
For loop exceution  started --
the value of i is :10
the value of i is :9
the value of i is :8
the value of i is :7
the value of i is :6
the value of i is :5
the value of i is :4
the value of i is :3
the value of i is :2
the value of i is :1
For loop exceution  ended  --
For loop exceution  started -2
the value of i is :10
the value of i is :8
the value of i is :6
the value of i is :4
the value of i is :2
For loop exceution  ended  -2
*/
        
    

