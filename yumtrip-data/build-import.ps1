# Builds import-products.sql from products.json (Yumtrip catalog).
# Run:  powershell -File build-import.ps1   then   sqlcmd -S . -E -d nopcommerceproject -f 65001 -i import-products.sql
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$items = Get-Content -Raw -Encoding UTF8 "$here\products.json" | ConvertFrom-Json

function Q([string]$s) { "N'" + $s.Replace("'", "''") + "'" }
function SlugEn([string]$s) { (($s.ToLowerInvariant() -replace "[^a-z0-9]+", "-").Trim('-')) }
function SlugAr([string]$s) { (($s -replace "[\s'&()]+", "-") -replace "-+", "-").Trim('-') }

$catIds = @{ asia = 'Asian Snacks'; america = 'American Snacks'; europe = 'European Snacks'; arab = 'Arabic Snacks' }
$origin = @{ asia = @('Imported from Asia.', 'مستورد من آسيا.'); america = @('Imported from the Americas.', 'مستورد من أمريكا.'); europe = @('Imported from Europe.', 'مستورد من أوروبا.'); arab = @('From the Arab world and Turkey.', 'من العالم العربي وتركيا.') }

$sb = New-Object Text.StringBuilder
[void]$sb.AppendLine("SET NOCOUNT ON; SET XACT_ABORT ON; BEGIN TRAN;")
[void]$sb.AppendLine("DECLARE @tpl int = 3, @id int, @cat int, @now datetime2 = SYSUTCDATETIME();")
# idempotent: skip products whose SKU already exists
$n = @{}
foreach ($p in $items) {
    $n[$p.r] = 1 + [int]$n[$p.r]
    $i = $n[$p.r]
    $sku = "YT-{0}-{1:00}" -f $p.r.ToUpper(), $i
    $onHome = if ($i -le 2) { 1 } else { 0 }
    $new = if ($i -eq 3) { 1 } else { 0 }
    $fullEn = "<p>$($p.de)</p><p>$($origin[$p.r][0]) Hand-picked and packed with care by Yumtrip.</p>"
    $fullAr = "<p>$($p.da)</p><p>$($origin[$p.r][1]) منتقى ومغلّف بعناية من Yumtrip.</p>"
    [void]$sb.AppendLine(@"
IF NOT EXISTS (SELECT 1 FROM Product WHERE Sku = '$sku' AND Deleted = 0)
BEGIN
  INSERT INTO Product (Name,MetaKeywords,MetaTitle,Sku,ManufacturerPartNumber,Gtin,RequiredProductIds,AllowedQuantities,ProductTypeId,ParentGroupedProductId,VisibleIndividually,ShortDescription,FullDescription,AdminComment,ProductTemplateId,VendorId,ShowOnHomepage,MetaDescription,AllowCustomerReviews,ApprovedRatingSum,NotApprovedRatingSum,ApprovedTotalReviews,NotApprovedTotalReviews,SubjectToAcl,LimitedToStores,IsGiftCard,GiftCardTypeId,OverriddenGiftCardAmount,RequireOtherProducts,AutomaticallyAddRequiredProducts,IsDownload,DownloadId,UnlimitedDownloads,MaxNumberOfDownloads,DownloadExpirationDays,DownloadActivationTypeId,HasSampleDownload,SampleDownloadId,HasUserAgreement,UserAgreementText,IsRecurring,RecurringCycleLength,RecurringCyclePeriodId,RecurringTotalCycles,IsRental,RentalPriceLength,RentalPricePeriodId,IsShipEnabled,IsFreeShipping,ShipSeparately,AdditionalShippingCharge,DeliveryDateId,IsTaxExempt,TaxCategoryId,ManageInventoryMethodId,ProductAvailabilityRangeId,UseMultipleWarehouses,WarehouseId,StockQuantity,DisplayStockAvailability,DisplayStockQuantity,MinStockQuantity,LowStockActivityId,NotifyAdminForQuantityBelow,BackorderModeId,AllowBackInStockSubscriptions,OrderMinimumQuantity,OrderMaximumQuantity,AllowAddingOnlyExistingAttributeCombinations,DisplayAttributeCombinationImagesOnly,NotReturnable,DisableBuyButton,DisableWishlistButton,AvailableForPreOrder,PreOrderAvailabilityStartDateTimeUtc,CallForPrice,Price,OldPrice,ProductCost,CustomerEntersPrice,MinimumCustomerEnteredPrice,MaximumCustomerEnteredPrice,BasepriceEnabled,BasepriceAmount,BasepriceUnitId,BasepriceBaseAmount,BasepriceBaseUnitId,MarkAsNew,MarkAsNewStartDateTimeUtc,MarkAsNewEndDateTimeUtc,Weight,Length,Width,Height,AvailableStartDateTimeUtc,AvailableEndDateTimeUtc,DisplayOrder,Published,Deleted,CreatedOnUtc,UpdatedOnUtc,AgeVerification,MinimumAgeToPurchase)
  SELECT $(Q $p.en),NULL,NULL,'$sku',NULL,NULL,NULL,NULL,5,0,1,$(Q $p.de),$(Q $fullEn),NULL,ProductTemplateId,0,$onHome,NULL,1,0,0,0,0,0,0,0,0,NULL,0,0,0,0,0,0,NULL,0,0,0,0,NULL,0,0,0,0,0,0,0,1,0,0,0,0,0,0,1,0,0,0,200,1,0,0,1,1,0,0,1,20,0,0,0,0,0,0,NULL,0,$($p.p.ToString([Globalization.CultureInfo]::InvariantCulture)),0,0,0,0,0,0,0,0,0,0,$new,NULL,NULL,0.2,0,0,0,NULL,NULL,$i,1,0,@now,@now,0,0
  FROM Product WHERE Id = @tpl;
  SET @id = SCOPE_IDENTITY();
  SET @cat = (SELECT TOP 1 Id FROM Category WHERE Name = '$($catIds[$p.r])' AND Deleted = 0);
  INSERT INTO Product_Category_Mapping (CategoryId, ProductId, IsFeaturedProduct, DisplayOrder) VALUES (@cat, @id, 0, $i);
  INSERT INTO UrlRecord (EntityName, Slug, EntityId, IsActive, LanguageId) VALUES ('Product', $(Q (SlugEn $p.en)), @id, 1, 0), ('Product', $(Q (SlugAr $p.ar)), @id, 1, 2);
  INSERT INTO LocalizedProperty (LocaleKeyGroup, LocaleKey, LocaleValue, LanguageId, EntityId) VALUES
    ('Product','Name',$(Q $p.ar),2,@id), ('Product','ShortDescription',$(Q $p.da),2,@id), ('Product','FullDescription',$(Q $fullAr),2,@id);
END
"@)
}

# discount vouchers (brief: fixed value + percentage)
[void]$sb.AppendLine(@"
IF NOT EXISTS (SELECT 1 FROM Discount WHERE CouponCode = 'YUMFIRST')
  INSERT INTO Discount (Name,CouponCode,AdminComment,DiscountTypeId,UsePercentage,DiscountPercentage,DiscountAmount,MaximumDiscountAmount,StartDateUtc,EndDateUtc,RequiresCouponCode,IsCumulative,DiscountLimitationId,LimitationTimes,MaximumDiscountedQuantity,AppliedToSubCategories,IsActive,VendorId)
  VALUES (N'First order 10% off','YUMFIRST',N'Shown on the homepage hero',1,1,10,0,5,NULL,NULL,1,0,0,1,NULL,0,1,NULL);
IF NOT EXISTS (SELECT 1 FROM Discount WHERE CouponCode = 'SNACK3')
  INSERT INTO Discount (Name,CouponCode,AdminComment,DiscountTypeId,UsePercentage,DiscountPercentage,DiscountAmount,MaximumDiscountAmount,StartDateUtc,EndDateUtc,RequiresCouponCode,IsCumulative,DiscountLimitationId,LimitationTimes,MaximumDiscountedQuantity,AppliedToSubCategories,IsActive,VendorId)
  VALUES (N'3 JOD off any order','SNACK3',N'Fixed amount voucher',1,0,0,3,NULL,NULL,NULL,1,0,0,1,NULL,0,1,NULL);
UPDATE Discount SET IsActive = 0 WHERE CouponCode IN ('123','456');
COMMIT;
SELECT r = c.Name, products = COUNT(*) FROM Product p JOIN Product_Category_Mapping m ON m.ProductId = p.Id JOIN Category c ON c.Id = m.CategoryId WHERE p.Deleted = 0 GROUP BY c.Name;
SELECT Name, CouponCode, UsePercentage, DiscountPercentage, DiscountAmount, IsActive FROM Discount;
"@)
[IO.File]::WriteAllText("$here\import-products.sql", $sb.ToString(), (New-Object Text.UTF8Encoding $true))
"written $($items.Count) products"
