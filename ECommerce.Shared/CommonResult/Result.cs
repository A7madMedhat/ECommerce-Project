using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared.CommonResult
{
    public class Result
    {
        // IsSuccess
        // IsFailure
        // Errors [Code - Description - ErrorType]

        protected readonly List<Error> errors = [];
        public bool IsSuccess => errors.Count == 0;
        public bool IsFailure => !IsSuccess;
        public IReadOnlyList<Error> Errors => errors;
        // OK - Success
        protected Result()
        {

        }
        // Fail With Error
        protected Result(Error error)
        {
            errors.Add(error);
        }
        // Fail With Errors
        protected Result(List<Error> errors)
        {
            errors.AddRange(errors);
        }

        // Static Factory Methods
        public static Result OK() => new Result();
        public static Result Fail(Error error) => new Result(error);
        public static Result Fail(List<Error> errors) => new Result(errors);



    }

    public class Result<TValue> : Result
    {
        private readonly TValue value;
        public TValue Value => IsSuccess ? value : throw new InvalidOperationException("Can Not Access The Value Of Failed Result");

        // OK - Success With Value
        private Result(TValue _value) : base()
        {
            value = _value;
        }

        // Fail - Fail With Error
        private Result(Error error) : base(error)
        {
            value = default;
        }
        // Fail - Fail With Errors
        private Result(List<Error> errors) : base(errors)
        {
            value = default;
        }

        public static Result<TValue> OK(TValue value) => new Result<TValue>(value);
        public static Result<TValue> Fail(Error error) => new Result<TValue>(error);
        public static Result<TValue> Fail(List<Error> errors) => new Result<TValue>(errors);


        public static implicit operator Result<TValue>(TValue value) => OK(value);
        public static implicit operator Result<TValue>(Error error) => new Result<TValue>(error);
        public static implicit operator Result<TValue>(List<Error> errors) => new Result<TValue>(errors);


    }

}