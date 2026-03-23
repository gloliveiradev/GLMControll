create trigger RemoveFromInventory
on OrderItems
after insert
as
begin

	declare @getIdInventoryInserted int
	declare @getQtdInserted int

	set @getIdInventoryInserted = (select idInventory from inserted)
	set @getQtdInserted = (select orderItemQuantity from inserted)

	update Inventory 
	set inventoryQuantity = (inventoryQuantity - @getQtdInserted)
	where idInventory = @getIdInventoryInserted

end

