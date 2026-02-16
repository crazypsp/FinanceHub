using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceHub.Contracts.Common
{
    /// <summary>
    /// UI tarafında jQuery ile standart response okumayı kolaylaştırır.
    /// Başarılı/başarısız durumlarda tek format.
    /// </summary>
    public record ApiResult<T>(bool Success, T? Data, string? Error);

    public static class ApiResult
    {
        public static ApiResult<T> Ok<T>(T data) => new(true, data, null);
        public static ApiResult<T> Fail<T>(string error) => new(false, default, error);
    }
}
