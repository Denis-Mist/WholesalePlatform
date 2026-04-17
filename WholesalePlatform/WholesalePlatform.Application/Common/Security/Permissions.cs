namespace WholesalePlatform.Application.Common.Security;

public static class Permissions
{
    private const string Prefix = "Permission:";

    public static class Products
    {
        public const string Create = Prefix + "Products.Create";
        public const string Update = Prefix + "Products.Update";
        public const string Delete = Prefix + "Products.Delete";
        public const string View = Prefix + "Products.View";
    }

    public static class Customers
    {
        public const string Manage = Prefix + "Customers.Manage";
    }

    public static class Orders
    {
        public const string Create = Prefix + "Orders.Create";
        public const string ViewOwn = Prefix + "Orders.ViewOwn";
        public const string CancelOwn = Prefix + "Orders.CancelOwn";
    }
}

