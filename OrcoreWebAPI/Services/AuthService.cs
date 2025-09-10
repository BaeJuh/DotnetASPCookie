using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Primitives;
using OrcoreWebAPI.Events.Handlers;
using OrcoreWebAPI.Events.Models;
using OrcoreWebAPI.Models;
using System.Security.Claims;

namespace OrcoreWebAPI.Services
{
    public class AuthService
    {
        private readonly string[] headersToCheck = {
                "X-Forwarded-For",
                "X-Real-IP",
                "X-Client-IP",
                "CF-Connecting-IP",  // Cloudflare
                "X-Forwarded",
                "Forwarded-For",
                "Forwarded"
            };
        private readonly int COOKIE_EXPIRE_HOURS = 1;
        private readonly ConnectEventHandler connectEventHandler;
        public AuthService(ConnectEventHandler connectEventHandler) { this.connectEventHandler = connectEventHandler; }

        public async Task<LoginResponse> Login(LoginRequest request, HttpContext httpContext)
        {
            string clientIP = this.GetClientIPAddress(httpContext);

            //if(string.IsNullOrEmpty(id))
            //    {
            //    // IP 로깅 (실패)
            //    await _ipLogService.LogLoginAttemptAsync(id ?? "unknown", clientIP, false, "사용자 ID가 필요합니다.");

            //    return BadRequest("사용자 ID가 필요합니다.");
            //} => 클라이언트에서 막으면 이런 문제 없을거 같음

            // claims 생성
            List<Claim> claims = new()
            {
                new Claim(ClaimItem.Name, request.id),
                new Claim(ClaimItem.Id, request.id),
                new Claim(ClaimItem.ClientIP, clientIP),
                new Claim(ClaimItem.Language, request.lang)
            };

            ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            ClaimsPrincipal principal = new ClaimsPrincipal(identity);

            AuthenticationProperties authProperties = new AuthenticationProperties
            {
                IsPersistent = true, // 브라우저를 닫아도 쿠키 유지
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(COOKIE_EXPIRE_HOURS),
                AllowRefresh = true, // 슬라이딩 만료 허용
                IssuedUtc = DateTimeOffset.UtcNow,
                RedirectUri = null
            };

            await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

            ConnectLogEvent logItem = new ConnectLogEvent.Builder()
                .SetUserId(request.id)
                .SetAction("login")
                .SetIPAddress(clientIP)
                .SetDetails($"lang={request.lang}")
                .Build();
            connectEventHandler.SetLog(logItem);

            return new LoginResponse(true, clientIP);
        }

        public async Task<string> Logout(HttpContext httpContext)
        {
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            ConnectLogEvent logItem = new ConnectLogEvent.Builder()
                .SetUserId(httpContext.User?.Identity?.Name ?? "unknown")
                .SetAction("logout")
                .SetIPAddress(this.GetClientIPAddress(httpContext))
                .Build();
            connectEventHandler.SetLog(logItem);

            return httpContext.User?.Identity?.Name ?? "unknown";
        }

        private string GetClientIPAddress(HttpContext httpContext)
        {
            foreach (string headerName in this.headersToCheck)
            {
                if (httpContext.Request.Headers.TryGetValue(headerName, out StringValues headerValue))
                {
                    string headerStr = headerValue.ToString();
                    if (!string.IsNullOrEmpty(headerStr))
                    {
                        //string ip = headerStr.Split(',')[0].Trim();
                        //if (!string.IsNullOrEmpty(ip) && ip != "unknown")
                        //{
                        //    return ip;
                        //}

                        ReadOnlySpan<char> span = headerStr.AsSpan();
                        int commaIndex = span.IndexOf(',');
                        string ip = commaIndex > -1 ? span.Slice(0, commaIndex).ToString() : headerStr;

                        return ip.Trim();
                    }
                }
            }

            string? remoteIp = httpContext.Connection.RemoteIpAddress?.ToString();
            if (!string.IsNullOrEmpty(remoteIp) && remoteIp != "::1" && remoteIp != "127.0.0.1")
            {
                return remoteIp;
            }

            // 로컬 테스트
            if (remoteIp == "127.0.0.1" || remoteIp == "::1") return "localhost";

            return "unknown";
        }

    }


}
