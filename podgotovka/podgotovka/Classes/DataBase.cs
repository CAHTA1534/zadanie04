using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace podgotovka.Classes
{
    internal class DataBase
    {

        public static registerEntities Context  { get; }   = new registerEntities();
        public DataBase() { }
    }
}
