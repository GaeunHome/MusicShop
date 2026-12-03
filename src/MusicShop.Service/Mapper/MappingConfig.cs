using Mapster;
using MusicShop.Data.Entities;
using MusicShop.Library.Enums;
using MusicShop.Service.ViewModels.Account;
using MusicShop.Service.ViewModels.Admin;
using MusicShop.Service.ViewModels.Album;
using MusicShop.Service.ViewModels.Cart;
using MusicShop.Service.ViewModels.Coupon;
using MusicShop.Service.ViewModels.Home;
using MusicShop.Service.ViewModels.Shared;
using MusicShop.Service.ViewModels.Order;
using MusicShop.Service.ViewModels.Wishlist;
using MusicShop.Library.Helpers;

namespace MusicShop.Service.Mapper
{
    /// <summary>
    /// Mapster 映射設定（啟動時由 Program.cs 掃描註冊）
    /// 集中管理所有 Entity ↔ ViewModel 的映射規則
    /// 同名屬性自動對應，改名時只需修改 Entity + ViewModel，映射自動對應
    /// </summary>
    public class MappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            // ==================== User 映射 ====================
            config.NewConfig<AppUser, EditProfileViewModel>();
            config.NewConfig<EditProfileViewModel, AppUser>();

            config.NewConfig<AppUser, UserManagementViewModel>();

            // ==================== Album 映射 ====================
            // 導航屬性（Artist、ArtistCategory）可能為 null（未 Include 或資料不存在），
            // 因此所有透過導航屬性取值的映射都需加上 null 檢查，避免 NullReferenceException。
            config.NewConfig<Album, AlbumCardViewModel>()
                .Map(d => d.ArtistCategoryName,
                    s => s.Artist != null && s.Artist.ArtistCategory != null
                        ? s.Artist.ArtistCategory.Name : null)
                // 卡片只需顯示第一張封面圖，透過 GetFirstCoverUrl 從逗號分隔的多圖 URL 中取出首張
                .Map(d => d.CoverImageUrl, s => GetFirstCoverUrl(s.CoverImageUrl));

            config.NewConfig<Album, AlbumDetailViewModel>()
                .Map(d => d.ArtistCategoryId,
                    s => s.Artist != null ? s.Artist.ArtistCategoryId : (int?)null)
                // 詳細頁需要所有圖片，將逗號分隔字串拆分為 List 供輪播元件使用
                .Map(d => d.ImageUrls, s => SplitCoverUrls(s.CoverImageUrl))
                // RelatedAlbums 需要額外的資料庫查詢（依分類篩選），無法在映射階段完成，
                // 由 AlbumService.GetAlbumDetailViewModelAsync 手動賦值
                .Ignore(d => d.RelatedAlbums);

            config.NewConfig<Album, AlbumListItemViewModel>()
                .Map(d => d.ArtistCategoryName,
                    s => s.Artist != null && s.Artist.ArtistCategory != null
                        ? s.Artist.ArtistCategory.Name : null);

            config.NewConfig<Album, AlbumFormViewModel>();
            config.NewConfig<AlbumFormViewModel, Album>()
                .Ignore(d => d.Id)
                .Ignore(d => d.RowVersion!)
                .Ignore(d => d.CreatedAt);

            // ==================== Artist 映射 ====================
            config.NewConfig<Artist, ArtistFormViewModel>();
            config.NewConfig<ArtistFormViewModel, Artist>();

            config.NewConfig<Artist, ArtistListItemViewModel>()
                .Map(d => d.AlbumCount, s => s.Albums != null ? s.Albums.Count : 0);

            config.NewConfig<Artist, NavArtistItemViewModel>();

            // ==================== ArtistCategory 映射 ====================
            config.NewConfig<ArtistCategory, ArtistCategoryFormViewModel>();
            config.NewConfig<ArtistCategoryFormViewModel, ArtistCategory>();

            config.NewConfig<ArtistCategory, ArtistCategoryListItemViewModel>();

            // ==================== ProductType 映射 ====================
            config.NewConfig<ProductType, ProductTypeFormViewModel>();
            config.NewConfig<ProductTypeFormViewModel, ProductType>();

            config.NewConfig<ProductType, ProductTypeChildItemViewModel>();

            config.NewConfig<ProductType, NavCategoryItemViewModel>()
                .Ignore(d => d.Children);

            // ==================== FeaturedArtist 映射 ====================
            config.NewConfig<FeaturedArtist, FeaturedArtistListItemViewModel>()
                .Map(d => d.ArtistName, s => s.Artist != null ? s.Artist.Name : null)
                .Map(d => d.ProfileImageUrl, s => s.Artist != null ? s.Artist.ProfileImageUrl : null)
                .Map(d => d.AlbumCount,
                    s => s.Artist != null && s.Artist.Albums != null ? s.Artist.Albums.Count : 0);

            config.NewConfig<FeaturedArtist, FeaturedArtistFormViewModel>();
            config.NewConfig<FeaturedArtistFormViewModel, FeaturedArtist>()
                .Ignore(d => d.Id);

            // ==================== Banner 映射 ====================
            config.NewConfig<Banner, BannerDisplayViewModel>();

            config.NewConfig<Banner, BannerListItemViewModel>();

            config.NewConfig<Banner, BannerFormViewModel>();
            config.NewConfig<BannerFormViewModel, Banner>()
                .Ignore(d => d.Id);

            // ==================== Cart 映射 ====================
            config.NewConfig<CartItem, CartItemViewModel>()
                .Map(d => d.AlbumTitle,
                    s => s.Album != null ? s.Album.Title : DisplayConstants.UnknownProduct)
                .Map(d => d.CoverImageUrl,
                    s => s.Album != null ? s.Album.CoverImageUrl : null)
                .Map(d => d.Price,
                    s => s.Album != null ? s.Album.Price : 0m)
                .Map(d => d.MaxStock,
                    s => s.Album != null ? s.Album.Stock : 0);

            // ==================== Wishlist 映射 ====================
            config.NewConfig<WishlistItem, WishlistItemViewModel>()
                .Map(d => d.AlbumTitle,
                    s => s.Album != null ? s.Album.Title : DisplayConstants.UnknownProduct)
                .Map(d => d.ArtistName,
                    s => s.Album != null && s.Album.Artist != null
                        ? s.Album.Artist.Name : null)
                .Map(d => d.CoverImageUrl,
                    s => s.Album != null ? s.Album.CoverImageUrl : null)
                .Map(d => d.Price,
                    s => s.Album != null ? s.Album.Price : 0m)
                .Map(d => d.Stock,
                    s => s.Album != null ? s.Album.Stock : 0);

            // ==================== Coupon 映射 ====================
            config.NewConfig<Coupon, CouponListItemViewModel>()
                .Map(d => d.IssuedCount, s => s.UserCoupons != null ? s.UserCoupons.Count : 0)
                .Map(d => d.UsedCount, s => s.UserCoupons != null ? s.UserCoupons.Count(uc => uc.IsUsed) : 0);

            config.NewConfig<Coupon, CouponFormViewModel>();

            config.NewConfig<UserCoupon, UserCouponViewModel>()
                .Map(d => d.CouponName, s => s.Coupon != null ? s.Coupon.Name : DisplayConstants.Unknown)
                .Map(d => d.CouponDescription, s => s.Coupon != null ? s.Coupon.Description : null)
                .Map(d => d.CouponCode, s => s.Coupon != null ? s.Coupon.Code : "")
                .Map(d => d.DiscountType, s => s.Coupon != null ? s.Coupon.DiscountType : DiscountType.FixedAmount)
                .Map(d => d.DiscountValue, s => s.Coupon != null ? s.Coupon.DiscountValue : 0m)
                .Map(d => d.MaxDiscountAmount, s => s.Coupon != null ? s.Coupon.MaxDiscountAmount : null);

            config.NewConfig<UserCoupon, AvailableCouponViewModel>()
                .Map(d => d.UserCouponId, s => s.Id)
                .Map(d => d.CouponName, s => s.Coupon != null ? s.Coupon.Name : DisplayConstants.Unknown)
                .Map(d => d.DiscountType, s => s.Coupon != null ? s.Coupon.DiscountType : DiscountType.FixedAmount)
                .Map(d => d.DiscountValue, s => s.Coupon != null ? s.Coupon.DiscountValue : 0m)
                .Map(d => d.MaxDiscountAmount, s => s.Coupon != null ? s.Coupon.MaxDiscountAmount : null);

            // ==================== SystemSetting 映射 ====================
            config.NewConfig<SystemSetting, SystemSettingListItemViewModel>();

            config.NewConfig<SystemSetting, SystemSettingFormViewModel>();
            config.NewConfig<SystemSettingFormViewModel, SystemSetting>()
                .Ignore(d => d.Id)
                .Ignore(d => d.UpdatedAt)
                .Ignore(d => d.UpdatedBy!);

            // ==================== SelectItemViewModel 通用映射 ====================
            // 用於各種下拉選單：藝人、藝人分類、商品類型等（Name → Name 直接對應）
            config.NewConfig<Artist, SelectItemViewModel>();
            config.NewConfig<ArtistCategory, SelectItemViewModel>();
            config.NewConfig<ProductType, SelectItemViewModel>()
                .Map(d => d.ParentName, s => s.Parent != null ? s.Parent.Name : null);
            config.NewConfig<Album, SelectItemViewModel>()
                .Map(d => d.Name, s => s.Title);

            // ==================== Order 子項目映射 ====================
            config.NewConfig<OrderItem, OrderItemViewModel>()
                .Map(d => d.AlbumTitle,
                    s => s.Album != null ? s.Album.Title : DisplayConstants.UnknownProduct)
                .Map(d => d.CoverImageUrl,
                    s => s.Album != null ? s.Album.CoverImageUrl : null);

            config.NewConfig<OrderItem, OrderItemSummaryViewModel>()
                .Map(d => d.AlbumTitle,
                    s => s.Album != null ? s.Album.Title : DisplayConstants.UnknownProduct);

            config.NewConfig<OrderItem, OrderConfirmationItemViewModel>()
                .Map(d => d.AlbumTitle,
                    s => s.Album != null ? s.Album.Title : DisplayConstants.UnknownProduct);
        }

        /// <summary>
        /// 從逗號分隔的圖片 URL 字串取得第一張圖片
        /// </summary>
        private static string? GetFirstCoverUrl(string? coverImageUrl)
        {
            if (string.IsNullOrEmpty(coverImageUrl)) return null;
            var urls = coverImageUrl.Split(',', StringSplitOptions.RemoveEmptyEntries);
            return urls.Length > 0 ? urls[0] : null;
        }

        /// <summary>
        /// 將逗號分隔的圖片 URL 字串拆分為列表
        /// </summary>
        private static List<string> SplitCoverUrls(string? coverImageUrl)
        {
            if (string.IsNullOrEmpty(coverImageUrl)) return new List<string>();
            return coverImageUrl.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        }
    }
}
