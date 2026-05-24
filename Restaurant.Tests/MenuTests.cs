using Xunit;
using RestaurantManagementSystem.Models;

public class MenuTests
{
    [Fact]
    public void Test_Menu_Item_Not_Null()
    {
        var item = new MenuItem { Name = "Pizza" };
        Assert.NotNull(item);
    }
}