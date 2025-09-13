using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Common
{
    public class Result<T>
    {

        public bool Succeeded { get; set; }      // Operation status
        public string Message { get; set; }      // User-friendly message
        public T Data { get; set; }              // Actual returned data
        public List<string> Errors { get; set; } // List of error messages


        private Result(bool succeeded, string message, T data, List<string> errors)
        {
            Succeeded = succeeded;
            Message = message;
            Data = data;
            Errors = errors ?? new List<string>();
        }


        //Success factory method
        public static Result<T> Success(T data, string message = "")
        {
            return new Result<T>(true, message, data, null);
        }


        //Failure factory method
        public static Result<T> Failure(string message, List<string> errors = null)
        {
            return new Result<T>(false, message, default, errors);
        }

    }
}
