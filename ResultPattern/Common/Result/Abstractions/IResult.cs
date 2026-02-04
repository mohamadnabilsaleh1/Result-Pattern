using System;
using System.Collections.Generic;
using System.Text;

namespace ResultPattern.Common.Result.Abstractions
{
    public interface IResult
    {
        public bool IsSuccess { get; }
        public bool IsError { get; }
        public IReadOnlyCollection<Error> Errors { get; }
    }
    public interface IResult<out TValue> : IResult
    {
        TValue Value { get; }
    }
}
