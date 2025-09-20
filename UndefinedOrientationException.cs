using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace OOP6
{
    public class UndefinedOrientationException : Exception
    {
        public static bool CheckNullVector(Vector3D v)
        {
            if (v == null)
                return true;
            return v.X == 0 && v.Y == 0 && v.Z == 0;
        }
        public UndefinedOrientationException() 
            : base("Không thể xác định với vector O (0,0,0)") { }
    }
    //public class ZeroVectorAngleException : Exception
    //{
    //    public ZeroVectorAngleException() 
    //        : base("Không thể xác định góc với vector không") { }
    //}
}
