using StockFlow.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockFlow.Dominio.Comun
{
    public class Result
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public string? Error { get; }
        public ErrorType ErrorType { get; }

        protected Result(bool isSuccess, string? error, ErrorType errorType)
        {
            IsSuccess = isSuccess;
            Error = error;
            ErrorType = errorType;
        }

        public static Result Success() => new Result(true, null, ErrorType.None);
        public static Result Failure(string error, ErrorType errorType = ErrorType.Unexpected) =>
            new Result(false, error, errorType);
    }
    
    public class Result<T> : Result
    {
        public T? Value { get; }

        private Result(T? value, bool isSuccess, string? error, ErrorType errorType):base(isSuccess, error, errorType)
        {
            Value = value;
        }

        public static Result<T> Success(T value) => new Result<T>(value, true, null, ErrorType.None);
        public static new Result<T> Failure(string error, ErrorType errorType = ErrorType.Unexpected) =>
            new Result<T>(default, false, error, errorType);
    }
}
