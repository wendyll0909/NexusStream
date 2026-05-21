
```
NexusStream.API
├─ appsettings.Development.json
├─ appsettings.json
├─ Controllers
│  ├─ AuditController.cs
│  ├─ AuthController.cs
│  ├─ BidsController.cs
│  ├─ DashboardController.cs
│  ├─ DebugController.cs
│  ├─ InventoryController.cs
│  ├─ ProfileController.cs
│  ├─ SettingsController.cs
│  ├─ ShipmentsController.cs
│  ├─ SuppliersController.cs
│  └─ UsersController.cs
├─ Data
│  └─ ApplicationDbContext.cs
├─ docs
│  ├─ DEVELOPMENT_SECURITY_GUIDE.md
│  ├─ README.md
│  └─ SECURITY_AUDIT_REPORT.md
├─ DTOs
│  ├─ ApiResponseDTO.cs
│  ├─ BidDTO.cs
│  ├─ InventoryDTO.cs
│  ├─ LoginDTO.cs
│  ├─ MfaDTO.cs
│  ├─ RatingDTO.cs
│  ├─ RegisterDTO.cs
│  ├─ ShipmentDTO.cs
│  ├─ SupplierDTO.cs
│  ├─ UserResponseDTO.cs
│  └─ WarehouseSyncDTO.cs
├─ Filters
│  └─ ValidationFilter.cs
├─ global.json
├─ Helpers
│  ├─ JwtHelper.cs
│  └─ PasswordHelper.cs
├─ Middleware
│  └─ GlobalExceptionMiddleware.cs
├─ Migrations
│  ├─ 20260515073330_UpdateSupplierRatingScale.cs
│  ├─ 20260515073330_UpdateSupplierRatingScale.Designer.cs
│  ├─ 20260515075939_AddBidsModule.cs
│  ├─ 20260515075939_AddBidsModule.Designer.cs
│  ├─ 20260515080852_AddShipmentsModule.cs
│  ├─ 20260515080852_AddShipmentsModule.Designer.cs
│  ├─ 20260520061946_InitialCreate.cs
│  ├─ 20260520061946_InitialCreate.Designer.cs
│  └─ ApplicationDbContextModelSnapshot.cs
├─ Models
│  ├─ AuditLog.cs
│  ├─ Bid.cs
│  ├─ EncryptedData.cs
│  ├─ Inventory.cs
│  ├─ Shipment.cs
│  ├─ Supplier.cs
│  └─ User.cs
├─ NexusStream.API.csproj
├─ NexusStream.API.csproj.lscache
├─ NexusStream.API.http
├─ NexusStream.API.sln
├─ Program.cs
├─ Properties
│  └─ launchSettings.json
├─ README.md
├─ SECURITY_POLICY.md
├─ Services
│  ├─ AuditService.cs
│  ├─ CaptchaService.cs
│  ├─ EmailService.cs
│  ├─ EncryptionService.cs
│  ├─ OtpService.cs
│  └─ SanitizationService.cs
└─ wwwroot
   ├─ css
   │  └─ icons.css
   ├─ index.html
   ├─ js
   │  ├─ api.js
   │  ├─ auth.js
   │  ├─ config.js
   │  └─ sanitize.js
   ├─ layout.html
   └─ pages
      ├─ audit.html
      ├─ bids.html
      ├─ dashboard.html
      ├─ inventory.html
      ├─ profile.html
      ├─ settings.html
      ├─ shipments.html
      ├─ suppliers.html
      └─ users.html

```