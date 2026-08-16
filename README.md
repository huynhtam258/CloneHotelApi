# CloneHotelApi

Vì:

- Default project: `HotelListing.API`
- `HotelListingDbContext` nằm trong `HotelListing.API.Domain`
- Startup project là `HotelListing.API`

Chạy trong Package Manager Console:

```powershell
Add-Migration Initial `
    -Project HotelListing.API.Domain `
    -StartupProject HotelListing.API `
    -Context HotelListingDbContext
```

Hoặc viết trên một dòng:

```powershell
Add-Migration Initial -Project HotelListing.API.Domain -StartupProject HotelListing.API -Context HotelListingDbContext
```

Migration sẽ được tạo trong:

```text
HotelListing.API.Domain/Migrations
```

Sau đó cập nhật database:

```powershell
Update-Database -Project HotelListing.API.Domain -StartupProject HotelListing.API -Context HotelListingDbContext
```

Đồng thời bảo đảm `HotelListing.API` đã được chọn làm **Startup Project** trong Solution Explorer.