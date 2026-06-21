using System;
using System.Collections.Generic;
using System.Text;

namespace _05_C__05_Home_Work_Vector
{
    partial class MyVector
    {
        public double X { get; set; }
        public double Y { get; set; }

        public MyVector(double x = 0, double y = 0)
        {
            X = x;
            Y = y;
        }
        public override string ToString()
        {
            return $"({X}, {Y})";
        }

        public double leghthMyVector
        {
            get
            {
                return Math.Sqrt(X * X + Y * Y);
            }

        }

        public override bool Equals(object? obj)
        {
            MyVector other = obj as MyVector;
            if (other == null)
                return false;

            return this.X == other.X && this.Y == other.Y;
        }

        public double this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0:
                        return X;
                    case 1:
                        return Y;
                    default:
                        return 0;
                }
            }
            set
            {
                switch (index)
                {
                    case 0:
                        X = value;
                        break;
                    case 1:
                        Y = value;
                        break;
                }
            }
        }
    }
}
