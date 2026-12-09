using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HadisBLL.ApiResluts
{
    public class ApiResponse
    {
        public ApiResponseCode Status { get; set; }
        public string Message { get; set; }
        public object Data { get; set; }

        public ApiResponse(object data, string message, ApiResponseCode status)
        {
            Status = status;
            Message = message;
            Data = data;
        }

        public ApiResponse(object data, string message) : this(data, message, ApiResponseCode.Success)
        {
        }

        public ApiResponse(object data) : this(data, null, ApiResponseCode.Success)
        {
        }
        public ApiResponse() : this(null, null, ApiResponseCode.Success)
        {
        }
    }
}
