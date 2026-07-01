CREATE FUNCTION PromoCode_Check_Unique
(
    @PROMOCHECK NVARCHAR(10)
)
RETURNS INT
AS
BEGIN
    RETURN
        CASE 
            WHEN (SELECT COUNT(PromotionCode) FROM PromoCodes WHERE PromotionCode = @PROMOCHECK) >0 THEN 0
            ELSE 1
        END 
END
