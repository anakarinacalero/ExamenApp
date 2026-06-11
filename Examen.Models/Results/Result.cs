
namespace Examen.Models.Results
{
    public sealed class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Data { get; }
        public string? Error { get; }

        private Result(bool pIsSuccess, T? pData, string? pError)
        {
            IsSuccess = pIsSuccess;
            Data = pData;
            Error = pError;
        }

        public static Result<T> Success(T pData) => new(true, pData, null);
        public static Result<T> Failure(string pError) => new(false, default, pError);
    }

}
