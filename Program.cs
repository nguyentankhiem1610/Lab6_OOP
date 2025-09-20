/* một vector3D gồm các thông tin :x,y,z là tọa độ của vector:
 * 1 . khai báo lớp Vector3D với các thuộc tính x,y,z
 * 2. Bổ sung các phương thức : Xác định độ dài của vector , 
 * 3. Phương thức xác định phương của vector được chuẩn hóa (Nghĩa là vector được biểu diễn dưới dạng
 * tổ hợp tuyến tính của các đơn vị) . Hãy định nghĩa một UndefinedOrientationException để xác định trường hợp ngoại lệ
 * với vector không ( không thể biểu diễn)
 * 4. Phương thức xác định góc giữa hai vector thông qua operator overloading, VÍ DỤ operator @
 * 5. trong hàmk Main, sử dụng cấu trúc dạng generic List<Vector3D> để tạo một cấu trúc lưu trữ 5 vector3D
 * và kiểm tra thử các phép toán
 */

using System;
using System.Text;
using System.Collections.Generic;

namespace OOP6
{

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            List<Vector3D> vectors = new List<Vector3D>()
            {
                new Vector3D(6, 8, 0),
                new Vector3D(5, 7, 2),
                new Vector3D(0, 0, 0), 
                new Vector3D(8, 0, 2),
                new Vector3D(-1, -2, -2)
            };

            foreach (Vector3D v in vectors)
            {
                Console.WriteLine($"Vector: {v}");
                Console.WriteLine($"Độ dài: {v.Length()}");

                try
                {
                    Console.WriteLine($"Biểu diễn Phương: {v.Orientation()}");
                }
                catch (UndefinedOrientationException ex)
                {
                    Console.WriteLine($"Lỗi: {ex.Message}");
                }

                Console.WriteLine();
            }
            
            for (int i = 0; i < vectors.Count; i++)
            {
                for (int j = i + 1; j < vectors.Count; j++)
                {
                    try
                    {
                        double angle = vectors[i] & vectors[j];
                        Console.WriteLine($"Góc giữa {vectors[i]} và {vectors[j]} = {angle:F2} độ");
                    }
                    catch (UndefinedOrientationException ex)
                    {
                        Console.WriteLine($"Lỗi khi tính góc giữa {vectors[i]} và {vectors[j]} : {ex.Message}");
                    }
                }
            }
        }
    }
}
