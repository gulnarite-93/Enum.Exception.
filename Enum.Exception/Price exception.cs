using System;
using System.Collections.Generic;
using System.Text;

namespace Enum.Exception_
{
    public class PriceMustBeGreaterThanZeroException: Exception
    {
        public PriceMustBeGreaterThanZeroException() : base("Qiymət sıfırdan böyük olmalıdır") { }

       
    }
}
