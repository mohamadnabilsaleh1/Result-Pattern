using System;
using System.Collections.Generic;
using System.Text;

namespace ResultPattern.Common.Result
{
    public readonly record struct Error
    {
        public string Code { get; }
        public string Message { get; }
        public ErrorKindEnum ErrorKind { get; }
        private Error(string code, string message,ErrorKindEnum errorKind)
        {
            Code = code; 
            Message = message; 
            ErrorKind = errorKind;
        }
        public static Error Failure(string code = nameof(Failure), string message = "General Failure.")
            => new Error(code,message,ErrorKindEnum.Failure);
        public static Error Unexpected(string code = nameof(Unexpected), string message = "Unexpected Error.")
            => new Error(code, message, ErrorKindEnum.Unexpected);
        public static Error Validation(string code = nameof(Validation), string message = "Validation Error.")
            => new Error(code, message, ErrorKindEnum.Validation);
        public static Error Conflict(string code = nameof(Conflict), string message = "Conflict Error.")
            => new Error(code, message, ErrorKindEnum.Conflict);
        public static Error NotFound(string code = nameof(NotFound), string message = "NotFound Error.")
            => new Error(code, message, ErrorKindEnum.NotFound);
        public static Error Unauthorized(string code = nameof(Unauthorized), string message = "Unauthorized Error.")
            => new Error(code, message, ErrorKindEnum.Unauthorized);
        public static Error Forbidden(string code = nameof(Forbidden), string message = "Forbidden Error.")
            => new Error(code, message, ErrorKindEnum.Forbidden);
        public static Error Create(string code, string message, ErrorKindEnum errorKind)
            => new Error( code,  message, errorKind );
    }
}
