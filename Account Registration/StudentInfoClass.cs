using System;

namespace Account_Registration
{
    internal class StudentInfoClass
    {
        // Delegates
        public delegate long DelegateNumber(long number);
        public delegate string DelegateText(string txt);

        // Student Information
        public static string FirstName = string.Empty;
        public static string LastName = string.Empty;
        public static string MiddleName = string.Empty;
        public static string Address = string.Empty;
        public static string Program = string.Empty;

        public static long Age = 0;
        public static long ContactNo = 0;
        public static long StudentNo = 0;

        // Getter Methods
        public static string GetFirstName(string firstName)
        {
            return firstName;
        }

        public static string GetLastName(string lastName)
        {
            return lastName;
        }

        public static string GetMiddleName(string middleName)
        {
            return middleName;
        }

        public static string GetAddress(string address)
        {
            return address;
        }

        public static string GetProgram(string program)
        {
            return program;
        }

        public static long GetAge(long age)
        {
            return age;
        }

        public static long GetContactNo(long contactNo)
        {
            return contactNo;
        }

        public static long GetStudentNo(long studentNo)
        {
            return studentNo;
        }
    }
}