create trigger UpdateOrderPrice
on OrderItems
after insert
as
begin

    declare @idPedInserted int
    declare @qntdPedInserted int
    declare @totalPricePedInserted money

    set @idPedInserted = (select idOrder from inserted)
    set @totalPricePedInserted = (select orderItemPrice from inserted)
    set @qntdPedInserted = (select orderItemQuantity from inserted)

    update [Order] 
    set totalPrice = totalPrice + (@totalPricePedInserted * @qntdPedInserted) 
    where idOrder = @idPedInserted

end

