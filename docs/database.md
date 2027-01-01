# 資料庫架構

## 主要資料表

| 資料表 | 說明 | 關鍵欄位 |
|--------|------|---------|
| **Albums** | 專輯資訊 | Title, Price, Stock, RowVersion (並發控制), IsDeleted (軟刪除) |
| **Artists** | 藝人/團體 | Name, ProfileImageUrl, IsActive, DisplayOrder |
| **ArtistCategories** | 藝人分類 | Name（BOY GROUP / GIRL GROUP / SOLO） |
| **ProductTypes** | 商品類型（階層式） | Name, ParentId（支援父子關係） |
| **Orders** | 訂單主檔 | UserId, TotalAmount, Status, MerchantTradeNo, DiscountAmount, RowVersion |
| **OrderItems** | 訂單明細 | OrderId, AlbumId, Quantity, UnitPrice |
| **CartItems** | 購物車項目 | UserId, AlbumId, Quantity |
| **WishlistItems** | 收藏清單項目 | UserId, AlbumId, AddedAt（唯一索引） |
| **Banners** | 首頁幻燈片 | ImageUrl, AlbumId, DisplayOrder, IsActive |
| **FeaturedArtists** | 精選藝人 | ArtistId, DisplayOrder, IsActive |
| **Coupons** | 優惠券模板 | Code, DiscountType, DiscountValue, MaxDiscountAmount, ValidDays |
| **UserCoupons** | 使用者持有的優惠券 | UserId, CouponId, ExpiresAt, IsUsed, OrderId, Source |
| **SystemSettings** | 系統參數（Key-Value） | Key, Value（維護模式、站名、公告等） |
| **PasswordHistories** | 密碼歷史 | UserId, PasswordHash（防止重複使用舊密碼） |
| **AspNetUsers** | 使用者資料 | Email, FullName, Birthday, Gender, PreferredTwoFactorMethod |
| **AspNetRoles** | 角色資料 | User, Admin, SuperAdmin |

## 關鍵關聯

| 關聯 | 刪除行為 |
|------|---------|
| Artist → ArtistCategory (多對一) | Restrict |
| Album → Artist (多對一) | Restrict |
| Album → ProductType (多對一) | Restrict |
| ProductType → ProductType (自我關聯) | Restrict |
| Order → User (多對一) | Cascade |
| Order → OrderItems (一對多) | Cascade |
| OrderItem → Album (多對一) | Restrict |
| CartItem → User / Album | Cascade / Restrict |
| WishlistItem → User / Album | Cascade / Cascade |
| Banner → Album (多對一) | SetNull |
| FeaturedArtist → Artist (多對一) | Cascade |
| UserCoupon → User (多對一) | Cascade |
| UserCoupon → Coupon (多對一) | Restrict |
| UserCoupon ↔ Order (雙向可選) | NoAction |
| PasswordHistory → User (多對一) | Cascade |
