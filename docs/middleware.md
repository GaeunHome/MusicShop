# 中間件管線

```
Request
  │
  ▼
┌─────────────────────────────┐
│  GlobalExceptionMiddleware  │  全域例外攔截（403/404/409/500）
├─────────────────────────────┤
│  SecurityHeadersMiddleware  │  CSP、X-Frame-Options、X-Content-Type-Options
├─────────────────────────────┤
│  CorrelationIdMiddleware    │  請求關聯識別碼（Serilog 追蹤）
├─────────────────────────────┤
│  StatusCodePages            │  狀態碼錯誤頁（ReExecute 至 /Home/Error）
├─────────────────────────────┤
│  HSTS                       │  僅非 Development 環境
├─────────────────────────────┤
│  HttpsRedirection           │  HTTP 轉到 HTTPS
├─────────────────────────────┤
│  Response Compression       │  Brotli + Gzip
├─────────────────────────────┤
│  Static Files               │  靜態資源（CSS/JS/Images）
├─────────────────────────────┤
│  Serilog Request Logging    │  結構化請求日誌
├─────────────────────────────┤
│  Routing                    │  選擇端點
├─────────────────────────────┤
│  Session                    │  登入驗證碼
├─────────────────────────────┤
│  Response Caching           │  搭配 [ResponseCache]
├─────────────────────────────┤
│  Rate Limiter               │  全域每 IP 200；API 30、Auth 10 req/min
├─────────────────────────────┤
│  Authentication             │  Cookie + Google + LINE
├─────────────────────────────┤
│  Authorization              │  角色授權（User/Admin/SuperAdmin）
├─────────────────────────────┤
│  MaintenanceModeMiddleware  │  維護模式（Admin / SuperAdmin 放行，/health 不攔截）
├─────────────────────────────┤
│  Endpoints                  │  /health 健康檢查、Controller Action
└─────────────────────────────┘
  │
  ▼
Response
```

## 各步驟說明

依 `Program.cs` 的註冊順序（順序重要）：

1. `GlobalExceptionMiddleware` — 全域例外攔截
2. `SecurityHeadersMiddleware` — 安全標頭（CSP、X-Frame-Options 等）
3. `CorrelationIdMiddleware` — 請求關聯識別碼
4. `StatusCodePages` — 狀態碼錯誤頁面（`UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}")`）
5. `Hsts` — 只在非 Development 環境啟用
6. `HttpsRedirection` — HTTP 轉到 HTTPS（開發與正式環境都啟用）
7. `ResponseCompression` — Brotli + Gzip 壓縮
8. `StaticFiles` — 靜態資源
9. `SerilogRequestLogging` — 請求日誌（`/health` 記為 Debug）
10. `Routing`
11. `Session` — 登入驗證碼存在 Session
12. `ResponseCaching` — 搭配 `[ResponseCache]` 使用
13. `RateLimiter` — 速率限制
14. `Authentication` / `Authorization` — 身份驗證與授權
15. `MaintenanceModeMiddleware` — 維護模式（需在 Auth 之後，已登入的 Admin / SuperAdmin 放行；`/Admin`、`/Account/Login`、`/health` 與靜態資源路徑不攔截）
16. 端點：`/health` 健康檢查（`MapHealthChecks`，寫在 `ResponseCaching` 之後，但和其他端點一樣在管線最後執行）、`MapStaticAssets`、areas 路由與預設路由
