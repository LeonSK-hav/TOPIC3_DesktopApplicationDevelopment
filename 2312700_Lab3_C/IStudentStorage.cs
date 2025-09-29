using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2312700_Lab3_C
{
    public interface IStudentStorage
    {

        List<Student> Doc(string filename);
        void Ghi(string filename, List<Student> students);
    }
}
