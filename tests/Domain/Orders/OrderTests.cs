using GoodHamburguer.Domain.Orders;
using GoodHamburguer.Domain.Orders.Enums;
using GoodHamburguer.Domain.Orders.Exceptions;
using tests.Domain.Builders;

namespace tests.Domain.Orders;

public class OrderTests
{
    public class Creation
    {
        [Fact]
        public void Create_GivenEmptyList_ShouldThrowItemsNotFoundToOrderException()
        {
            var items = new List<Item>();

            var action = () => Order.Create(items);

            action.Should().Throw<ItemsNotFoundToOrderException>()
                .WithMessage("No items have been added");
        }

        [Fact]
        public void Create_GivenSingleBurger_ShouldCreateOrderWithIdAndSubTotalEqualToPrice()
        {
            var items = new List<Item> { ItemBuilder.XBurger() };

            var order = Order.Create(items);

            order.Id.Should().NotBeEmpty();
            order.SubTotal.Should().Be(5.00m);
            order.Total.Should().Be(5.00m);
            order.Discount.Should().Be(0m);
            order.Items.Should().HaveCount(1);
        }

        [Fact]
        public void Create_GivenSingleItem_ShouldNotApplyDiscount()
        {
            var items = new List<Item> { ItemBuilder.Batata() };

            var order = Order.Create(items);

            order.Discount.Should().Be(0m);
            order.Total.Should().Be(order.SubTotal);
        }

        [Fact]
        public void Create_GivenTwoBurgers_ShouldThrowLimitOneItemPerCategoryException()
        {
            var items = new List<Item> { ItemBuilder.XBurger(), ItemBuilder.XBacon() };

            var action = () => Order.Create(items);

            action.Should().Throw<LimitOneItemPerCategoryException>()
                .WithMessage("Only one item per category is allowed.");
        }

        [Fact]
        public void Create_GivenTwoFries_ShouldThrowLimitOneItemPerCategoryException()
        {
            var items = new List<Item> { ItemBuilder.Batata(), ItemBuilder.Batata() };

            var action = () => Order.Create(items);

            action.Should().Throw<LimitOneItemPerCategoryException>();
        }

        [Fact]
        public void Create_GivenTwoDrinks_ShouldThrowLimitOneItemPerCategoryException()
        {
            var items = new List<Item> { ItemBuilder.Refrigerante(), ItemBuilder.Refrigerante() };

            var action = () => Order.Create(items);

            action.Should().Throw<LimitOneItemPerCategoryException>();
        }

        [Fact]
        public void Create_GivenDuplicateCategoryWithDifferentBurgers_ShouldThrowException()
        {
            var items = new List<Item>
            {
                ItemBuilder.XEgg(),
                ItemBuilder.XBacon(),
                ItemBuilder.Batata()
            };

            var action = () => Order.Create(items);

            action.Should().Throw<LimitOneItemPerCategoryException>();
        }

        [Fact]
        public void Create_GivenValidItems_ShouldGenerateUniqueNonEmptyId()
        {
            var order1 = Order.Create(new List<Item> { ItemBuilder.XBurger() });
            var order2 = Order.Create(new List<Item> { ItemBuilder.XBurger() });

            order1.Id.Should().NotBeEmpty();
            order2.Id.Should().NotBeEmpty();
            order1.Id.Should().NotBe(order2.Id);
        }

        [Fact]
        public void Create_GivenValidItems_ShouldPopulateOrderItemsWithCapturedPrice()
        {
            var burger = ItemBuilder.XBacon();
            var fries = ItemBuilder.Batata();

            var order = Order.Create(new List<Item> { burger, fries });

            order.Items.Should().HaveCount(2);
            order.Items.Should().AllSatisfy(oi =>
            {
                oi.Id.Should().NotBeEmpty();
                oi.Price.Should().BeGreaterThan(0m);
            });

            order.Items.Select(i => i.ItemId).Should().Contain(new[] { burger.Id, fries.Id });
            order.Items.Select(i => i.Price).Should().Contain(new[] { burger.Price, fries.Price });
        }
    }

    public class SubTotalCalc
    {
        [Fact]
        public void SubTotal_GivenXBurger_ShouldBeFive()
        {
            var order = Order.Create(new List<Item> { ItemBuilder.XBurger() });

            order.SubTotal.Should().Be(5.00m);
        }

        [Fact]
        public void SubTotal_GivenXBaconFriesAndDrink_ShouldSumAllPrices()
        {
            var order = Order.Create(new List<Item>
            {
                ItemBuilder.XBacon(),
                ItemBuilder.Batata(),
                ItemBuilder.Refrigerante()
            });

            order.SubTotal.Should().Be(11.50m);
        }

        [Fact]
        public void SubTotal_GivenFriesAndDrink_ShouldBeFourFifty()
        {
            var order = Order.Create(new List<Item>
            {
                ItemBuilder.Batata(),
                ItemBuilder.Refrigerante()
            });

            order.SubTotal.Should().Be(4.50m);
        }
    }

    public class DiscountCalc
    {
        [Fact]
        public void Discount_GivenOnlyBurger_ShouldBeZero()
        {
            var order = Order.Create(new List<Item> { ItemBuilder.XBurger() });

            order.Discount.Should().Be(0m);
        }

        [Fact]
        public void Discount_GivenOnlyFries_ShouldBeZero()
        {
            var order = Order.Create(new List<Item> { ItemBuilder.Batata() });

            order.Discount.Should().Be(0m);
        }

        [Fact]
        public void Discount_GivenOnlyDrink_ShouldBeZero()
        {
            var order = Order.Create(new List<Item> { ItemBuilder.Refrigerante() });

            order.Discount.Should().Be(0m);
        }

        [Fact]
        public void Discount_GivenFriesAndDrinkWithoutBurger_ShouldBeZero()
        {
            var order = Order.Create(new List<Item>
            {
                ItemBuilder.Batata(),
                ItemBuilder.Refrigerante()
            });

            order.Discount.Should().Be(0m);
        }

        public static IEnumerable<object[]> AllBurgers => new[]
        {
            new object[] { ItemBuilder.XBurger() },
            new object[] { ItemBuilder.XEgg() },
            new object[] { ItemBuilder.XBacon() }
        };

        [Theory]
        [MemberData(nameof(AllBurgers))]
        public void Discount_GivenBurgerAndFries_ShouldBeTenPercent(Item burger)
        {
            var order = Order.Create(new List<Item> { burger, ItemBuilder.Batata() });

            order.Discount.Should().Be(0.10m);
        }

        [Theory]
        [MemberData(nameof(AllBurgers))]
        public void Discount_GivenBurgerAndDrink_ShouldBeFifteenPercent(Item burger)
        {
            var order = Order.Create(new List<Item> { burger, ItemBuilder.Refrigerante() });

            order.Discount.Should().Be(0.15m);
        }

        [Theory]
        [MemberData(nameof(AllBurgers))]
        public void Discount_GivenFullCombo_ShouldBeTwentyPercent(Item burger)
        {
            var order = Order.Create(new List<Item>
            {
                burger,
                ItemBuilder.Batata(),
                ItemBuilder.Refrigerante()
            });

            order.Discount.Should().Be(0.20m);
        }
    }

    public class TotalCalc
    {
        [Fact]
        public void Total_GivenNoDiscount_ShouldEqualSubTotal()
        {
            var order = Order.Create(new List<Item> { ItemBuilder.XBurger() });

            order.Total.Should().Be(order.SubTotal);
        }

        [Fact]
        public void Total_GivenBurgerAndFries_ShouldBeSubTotalMinusTenPercent()
        {
            var order = Order.Create(new List<Item>
            {
                ItemBuilder.XBurger(),
                ItemBuilder.Batata()
            });

            order.SubTotal.Should().Be(7.00m);
            order.Total.Should().Be(6.30m);
        }

        [Fact]
        public void Total_GivenBurgerAndDrink_ShouldBeSubTotalMinusFifteenPercent()
        {
            var order = Order.Create(new List<Item>
            {
                ItemBuilder.XBurger(),
                ItemBuilder.Refrigerante()
            });

            order.SubTotal.Should().Be(7.50m);
            order.Total.Should().Be(6.375m);
        }

        [Fact]
        public void Total_GivenFullCombo_ShouldBeSubTotalMinusTwentyPercent()
        {
            var order = Order.Create(new List<Item>
            {
                ItemBuilder.XBurger(),
                ItemBuilder.Batata(),
                ItemBuilder.Refrigerante()
            });

            order.SubTotal.Should().Be(9.50m);
            order.Total.Should().Be(7.60m);
        }

        [Fact]
        public void Total_GivenXBaconFullCombo_ShouldApplyTwentyPercent()
        {
            var order = Order.Create(new List<Item>
            {
                ItemBuilder.XBacon(),
                ItemBuilder.Batata(),
                ItemBuilder.Refrigerante()
            });

            order.SubTotal.Should().Be(11.50m);
            order.Total.Should().Be(9.20m);
        }
    }

    public class Update
    {
        [Fact]
        public void Update_GivenEmptyList_ShouldThrowItemsNotFoundToOrderException()
        {
            var order = Order.Create(new List<Item> { ItemBuilder.XBurger() });

            var action = () => order.Update(new List<Item>());

            action.Should().Throw<ItemsNotFoundToOrderException>();
        }

        [Fact]
        public void Update_GivenNewItems_ShouldReplacePreviousItems()
        {
            var order = Order.Create(new List<Item> { ItemBuilder.XBurger() });

            order.Update(new List<Item>
            {
                ItemBuilder.XBacon(),
                ItemBuilder.Batata()
            });

            order.Items.Should().HaveCount(2);
            order.Items.Select(i => i.Price).Should().BeEquivalentTo(new[] { 7.00m, 2.00m });
        }

        [Fact]
        public void Update_GivenNewItems_ShouldRecalculateTotals()
        {
            var order = Order.Create(new List<Item> { ItemBuilder.XBurger() });

            order.Update(new List<Item>
            {
                ItemBuilder.XBurger(),
                ItemBuilder.Batata(),
                ItemBuilder.Refrigerante()
            });

            order.SubTotal.Should().Be(9.50m);
            order.Discount.Should().Be(0.20m);
            order.Total.Should().Be(7.60m);
        }

        [Fact]
        public void Update_GivenDuplicateItems_ShouldThrowLimitOneItemPerCategoryException()
        {
            var order = Order.Create(new List<Item> { ItemBuilder.XBurger() });

            var action = () => order.Update(new List<Item>
            {
                ItemBuilder.Batata(),
                ItemBuilder.Batata()
            });

            action.Should().Throw<LimitOneItemPerCategoryException>();
        }

        [Fact]
        public void Update_GivenNewItems_OrderIdShouldRemainTheSame()
        {
            var order = Order.Create(new List<Item> { ItemBuilder.XBurger() });
            var originalId = order.Id;

            order.Update(new List<Item> { ItemBuilder.XBacon() });

            order.Id.Should().Be(originalId);
        }
    }

    public class Invariants
    {
        [Fact]
        public void Items_AfterCreate_ShouldBeReadOnly()
        {
            var order = Order.Create(new List<Item> { ItemBuilder.XBurger() });

            order.Items.Should().BeAssignableTo<IReadOnlyList<OrderItem>>();
        }

        [Fact]
        public void Items_ShouldMatchOriginalItemPrice()
        {
            var burger = ItemBuilder.XBacon();
            var fries = ItemBuilder.Batata();

            var order = Order.Create(new List<Item> { burger, fries });

            order.Items.Single(i => i.ItemId == burger.Id).Price.Should().Be(burger.Price);
            order.Items.Single(i => i.ItemId == fries.Id).Price.Should().Be(fries.Price);
        }

        [Fact]
        public void Items_ShouldHaveGeneratedNonEmptyIds()
        {
            var order = Order.Create(new List<Item>
            {
                ItemBuilder.XBurger(),
                ItemBuilder.Batata(),
                ItemBuilder.Refrigerante()
            });

            order.Items.Should().OnlyContain(i => i.Id != Guid.Empty);
            order.Items.Select(i => i.Id).Should().OnlyHaveUniqueItems();
        }
    }
}