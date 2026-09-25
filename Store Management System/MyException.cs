using System.Threading.Channels;
using System.Xml.Serialization;

namespace Store_Management_System
{
    public class MyException : Exception
    {

        public override string Message => "your input is not valid";


    }
}
