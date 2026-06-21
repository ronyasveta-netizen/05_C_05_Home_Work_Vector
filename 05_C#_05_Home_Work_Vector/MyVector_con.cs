using System;
using System.Collections.Generic;
using System.Text;

namespace _05_C__05_Home_Work_Vector
{
    partial class MyVector
    {
        public static MyVector operator +(MyVector one, MyVector two)
        {
            return new MyVector(one.X + two.X, one.Y + two.Y);
        }
        public static MyVector operator -(MyVector one, MyVector two)
        {
            return new MyVector(one.X - two.X, one.Y - two.Y);
        }
        // * 3 перегрузки
        public static MyVector operator *(MyVector one, double num)
        {
            return new MyVector(one.X * num, one.Y * num);
        }
        public static MyVector operator *(double num, MyVector one) // навпаки число на вектор
        {
            return new MyVector(one.X * num, one.Y * num);
        }
        public static double operator *(MyVector one, MyVector two)
        {
            return one.X * two.X + one.Y * two.Y;
        }

        public static bool operator ==(MyVector one, MyVector two)
        {
            if (ReferenceEquals(one, two))
                return true;

            if (one is null || two is null)
                return false;

            return one.Equals(two);
        }
        public static bool operator !=(MyVector one, MyVector two)
        {
            return !(one == two);
        }

        public static bool operator true(MyVector one)
        {
            return one.X != 0 || one.Y != 0;
        }
        public static bool operator false(MyVector one)
        {
            return one.X == 0 && one.Y == 0;
        }

        public static MyVector operator -(MyVector one)
        {
            return new MyVector(-one.X, -one.Y);
        }

        public static MyVector operator ++(MyVector one)
        {
            MyVector tmp = new MyVector(1,1);
            return one + tmp;
        }
        public static MyVector operator --(MyVector one)
        {
            MyVector tmp = new MyVector(1, 1);
            return one - tmp;
        }

        public static explicit operator double(MyVector one)
        {
            return Math.Sqrt(one.X * one.X + one.Y * one.Y);
        }

    }
}
