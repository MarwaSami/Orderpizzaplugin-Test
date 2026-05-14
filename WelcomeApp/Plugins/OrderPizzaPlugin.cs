using Microsoft.SemanticKernel;
using System.ComponentModel;


namespace WelcomeApp
{
    public class OrderPizzaPlugin
    {
        [KernelFunction("get_pizza_menu")]
        [Description("Get the pizza menu")]
        public List<Menu> GetPizzaMenuAsync()
        {
            return new List<Menu>()
            {
                new Menu() {Id=1, Title = "Cheese Pizza", Description = "Pizza with Chees", Price = 100 },
                new Menu() {Id=2,Title = "Veggie Pizza", Description = "Pizza with Veggies", Price = 150 },
                new Menu() {Id=3, Title = "Pepperoni Pizza", Description = "Pizza with Pepperoni", Price = 200 },
                new Menu() {Id=4, Title = "BBQ Chicken Pizza", Description = "Pizza with BBQ Chicken", Price = 250 },
                new Menu() {Id=5,Title = "Hawaiian Pizza", Description = "Pizza with Ham and Pineapple", Price = 300 },

            };
        }
        [KernelFunction("add_pizza_to_cart")]
        [Description("Add to Cart")]
        public List<CartItem> AddPizzaToCart(List<CartItem> items,int menuId, int quantity)
        {
            // Logic to add pizza to cart
            Menu menu = GetPizzaMenuAsync().FirstOrDefault(m => m.Id == menuId);
            if(menu != null)
            {
                items.Add(new CartItem() { Menu = menu, Quantity = quantity });
            }
            return items;
        }
        [KernelFunction("get_cart_total_price")]
        [Description("get total price")]
        public float get_cart_total_price(List<CartItem> items)
        {
            float totalPrice = 0;
            foreach(var item in items)
            {
                totalPrice += item.Menu.Price * item.Quantity;
            }
            return totalPrice;
        }
        [KernelFunction("clear_cart")]
        [Description("clear cart")]
        public void clear_cart(List<CartItem> items)
        {
            items.Clear();
        }
        [KernelFunction("checkout")]
        [Description("Checkouts the user's cart; this function will retrieve the payment from the user and complete the order.")]
        public Cart checkout(List<CartItem> items)
        {
            // Logic to process the order
            float totalPrice = get_cart_total_price(items);
            return new Cart() { Items = items, TotalPrice = totalPrice };
        }



    }
  
    public class Menu
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public float Price { get; set; }
    }
    public class CartItem
    {
        public Menu Menu { get; set; }
        public int Quantity { get; set; }
    }
    public class Cart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();
        public float TotalPrice { get; set; }
    }

}
