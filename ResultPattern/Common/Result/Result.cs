using ResultPattern.Common.Result.Abstractions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.Json.Serialization;

namespace ResultPattern.Common.Result
{

    public static class Result
    {
        public static Success Success => default;
        public static Updated Created => default;
        public static Created Updated => default;
        public static Deleted Deleted => default;
    }

    public class Result<TValue> : IResult<TValue>
    {
        private readonly TValue _value  = default!;
        private readonly List<Error>? _errors = null;
        public bool IsSuccess { get; }


        [JsonConstructor]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("For serializer only.", true)]
        public Result(TValue? value, List<Error>? errors,bool isSuccess)
        {
            if (isSuccess)
            {
                if(value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }
                _value = value;
                IsSuccess = true;
                _errors = new List<Error>();
                
            }
            else
            {
                if(errors == null || errors.Count == 0)
                {
                    throw new ArgumentException("Provide at least one error.", nameof(errors));
                }
                IsSuccess = false;
                _errors = errors;
                _value = default!;
                
            }
        }

        public Result(TValue value)
        {
            if(value is null)
            {
                throw new ArgumentNullException(nameof(value));
            }
            _value = value;
            IsSuccess = true;
        }
        public Result(Error error)
        {
            _errors = [error];
            IsSuccess = false;
        }
        public Result(List<Error> errors)
        {
            if (errors is null || errors.Count == 0)
            {
                throw new ArgumentException("Cannot create an ErrorOr<TValue> from an empty collection of errors. Provide at least one error.", nameof(errors));
            }
            _errors = errors;
            IsSuccess = false;
        }
        public TValue Value => IsSuccess ? _value! : default!;


        public bool IsError => !IsSuccess;

        public IReadOnlyCollection<Error> Errors => IsError ? _errors! : Array.Empty<Error>();
        public Error TopError => (_errors?.Count > 0) ? _errors[0] : default;

        public static implicit operator Result<TValue>(TValue value)
            => new Result<TValue>(value);

        public static implicit operator Result<TValue>(Error error)
            => new Result<TValue>(error);

        public static implicit operator Result<TValue>(List<Error> errors)
            => new Result<TValue>(errors);
        public TNextValue Match<TNextValue>(Func<TValue, TNextValue> onValue, Func<IReadOnlyCollection<Error>, TNextValue> onError)
            => IsSuccess ? onValue(_value) : onError(Errors);


    }

    public readonly record struct Success;
    public readonly record struct Updated;

    public readonly record struct Created;

    public readonly record struct Deleted;

}
