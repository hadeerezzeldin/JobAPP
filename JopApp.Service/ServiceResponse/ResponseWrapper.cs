using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JopApp.Service.ServiceResponse
{
    public enum ErrorTypes
    {
        None=0,
        NotFound = 2,
        ValidationError = 4,
        Unauthorized = 8,
        InternalServerError = 16


    }
    public class ResponseWrapper<T>
    {
        public T Data { get; set; }
       public bool IsSuccess=>Errors.Count<=0;
        public List<ErrorTypes> Errors { get; set; }= new List<ErrorTypes>();
    }
}
