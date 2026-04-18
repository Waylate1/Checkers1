using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Checkers1
{
    public class Board
    {
        bool[,] Grid = new bool [50, 50];

        public int Rows = 20;

        public int Columns = 20;

     

        //public void PrintBoard()
        //{
        //    for (int b = 0; b < Rows; b++ )
        //    {
        //        Grid[b, 1] = true;
        //        Console.Write(Grid[b, 1]);
        //        Grid[1, b] = true;
        //        Console.Write(Grid[b, 3]);
        //        for (int e = 0; e < Columns; e++ )
        //        {
        //             Grid[b, e] = false;
        //            Console.Write(Grid[b, e]);
        //        }
        //        Console.WriteLine();
        //    }

        //    for (int b = 0; b < Rows; b++)
        //    {
        //        for (int e = 0; e < Columns; e++)
        //        {
        //            Grid[b, e] = true;
        //            Console.Write(Grid[b, e]);
        //        }
        //        Console.WriteLine();
        //    }
        //}
    }
}

