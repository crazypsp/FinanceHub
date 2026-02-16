using System.Globalization;
using FinanceHub.Application.Abstractions.Context;

namespace FinanceHub.Api.Context;

public class HttpCurrentContext : ICurrentContext
{
    private readonly IHttpContextAccessor _acc;

    public HttpCurrentContext(IHttpContextAccessor acc) => _acc = acc;

    public Guid CompanyId
    {
        get
        {
            var http = _acc.HttpContext!;
            // 1) Claim (ileride)
            var claim = http.User?.Claims?.FirstOrDefault(c => c.Type is "company_id" or "CompanyId")?.Value;
            if (Guid.TryParse(claim, out var cid)) return cid;

            // 2) Dev header (şimdilik)
            if (http.Request.Headers.TryGetValue("X-Company-Id", out var h) && Guid.TryParse(h, out cid))
                return cid;

            throw new InvalidOperationException("CompanyId bulunamadı. (claim veya X-Company-Id header gerekli)");
        }
    }

    public Guid? UserId
    {
        get
        {
            var http = _acc.HttpContext!;
            var claim = http.User?.Claims?.FirstOrDefault(c => c.Type is "sub" or "UserId")?.Value;
            return Guid.TryParse(claim, out var uid) ? uid : null;
        }
    }

    public string CultureName
    {
        get
        {
            var http = _acc.HttpContext!;
            // Accept-Language: "tr-TR,tr;q=0.9,en-US;q=0.8"
            var al = http.Request.Headers.AcceptLanguage.ToString();
            if (string.IsNullOrWhiteSpace(al)) return "en-US";
            var first = al.Split(',')[0].Trim();
            // Geçerli culture değilse fallback
            try { _ = CultureInfo.GetCultureInfo(first); return first; } catch { return "en-US"; }
        }
    }
}
