using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Exceptions.Enum;

namespace ServicesException
{
    public class BusinessException:Exception
    {
        public BestStoreApi.Exceptions.Enum.StatusCode StatusCode { get; }

        public BusinessException(string message, StatusCode statusCode)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
