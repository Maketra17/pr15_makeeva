using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr15_makeeva
{
    class Student
    {
        private string famil;
        private DateTime data;
        private string nomer;

        private static List<Student> vceStudents = new List<Student>();
        public Student(string famil, DateTime data, string nomer)
        {
            this.famil = famil;
            this.data = data;
            this.nomer = nomer;
        }
        public string GetFamil()
        {
            return famil;
        }
        public DateTime GetData()
        {
            return data;
        }
        public string GetNomer()
        {
            return nomer;
        }

        public void SetFamil(string newFamil)
        {
            famil = newFamil;
        }
        public void SetData(DateTime newData)
        {
            data = newData;
        }
        public void SetNomer(string newNomer)
        {
            nomer = newNomer;
        }


        public static bool AddStudent(string famil, DateTime data, string nomer)
        {
            try
            {
                Student newStudent = new Student(famil, data, nomer);
                vceStudents.Add(newStudent);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool YdalitPoFamil(string famil)
        {
            for (int q = 0; q < vceStudents.Count; q++)
            {
                if (vceStudents[q].GetFamil() == famil)
                {
                    vceStudents.RemoveAt(q);
                     return true;
                }
            }
            return false;
        }

        public static void SortPoFamil()
        {
            for (int q = 0; q < vceStudents.Count - 1; q++)
            {
                for (int qq = 0; qq < vceStudents.Count - 1 - q; qq++)
                {
                    if (string.Compare(vceStudents[qq].GetFamil(), vceStudents[qq + 1].GetFamil()) > 0)
                    {
                        Student temp = vceStudents[qq];
                        vceStudents[qq] = vceStudents[qq + 1];
                        vceStudents[qq + 1] = temp;
                    }
                }
            }
        }
        public static List<Student> GetVceStudents()
        {
            return vceStudents;
        }

        public static int GetStudentsCount()
        {
            return vceStudents.Count;
        }


        public static void YdalutVce()
        {
            vceStudents.Clear();
        }

        public override string ToString()
        {
            return $"{famil} | {data:dd.MM.yyyy} | {nomer}";
        }

    }
}
