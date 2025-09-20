using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP6
{
    public class Vector3D
    {
        public double X { get ; set; }
        public double Y { get; set; }
        public double Z { get; set; }

        public Vector3D(double x, double y, double z)
        {
            this.X = x; 
            this.Y = y; 
            this.Z = z;
        }
        public double Length()
        {
            return Math.Round(Math.Sqrt(X * X + Y * Y + Z * Z),3);
        }
        public string Orientation()
        {
            try
            {
                Vector3D v = new Vector3D(X, Y, Z);
                UndefinedOrientationException.CheckNullVector(v);
                return $"{X}i + {Y}j + {Z}k";
            }
            catch (UndefinedOrientationException ex)
            {
               return$"{ex.Message}";
            }
        }
            //Vector3D v = new Vector3D(X, Y, Z);
            //if (UndefinedOrientationException.CheckNullVector(v))
            //    throw new UndefinedOrientationException();

            //return $"{X}i + {Y}j + {Z}k";
        
        public static double operator &(Vector3D v1, Vector3D v2)
        {
            try
            {
                double dot = v1.X * v2.X + v1.Y * v2.Y + v1.Z * v2.Z;
                double len1 = v1.Length();
                double len2 = v2.Length();

                if (len1 == 0 || len2 == 0)
                    throw new UndefinedOrientationException();

                return Math.Acos(dot / (len1 * len2)) * 180 / Math.PI;
            }
            catch (UndefinedOrientationException)
            {
                return 0;
            }
        }

        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }
    }
}
