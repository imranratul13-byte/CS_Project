using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainManagementSystem
{
    // ==========================================
    // 1. INTERFACE
    // ==========================================

    public interface IEntity
    {
        int Id { get; set; }
    }

    public interface IRepository<T> where T : IEntity
    {
        void Add(T item);
        List<T> GetAll();
        T GetById(int id);
        void Update(T item);
        void Delete(int id);
    }

    // ==========================================
    // 2. MODEL CLASSES
    // ==========================================

    public class Supplier : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Phone: {Phone}, Address: {Address}";
        }
    }

    public class Product : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int SupplierId { get; set; }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Price: {Price:C}, " +
                   $"Stock: {StockQuantity}, Supplier ID: {SupplierId}";
        }
    }

    public class PurchaseOrder : IEntity
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";

        public override string ToString()
        {
            return $"Order ID: {Id}, Product ID: {ProductId}, " +
                   $"Quantity: {Quantity}, Total: {TotalAmount:C}, Status: {Status}";
        }
    }

    // ==========================================
    // 3. GENERIC REPOSITORY
    // ==========================================

    public class Repository<T> : IRepository<T>
        where T : class, IEntity
    {
        private readonly List<T> items = new List<T>();

        public void Add(T item)
        {
            if (GetById(item.Id) != null)
                throw new InvalidOperationException("ID already exists.");

            items.Add(item);
        }

        public List<T> GetAll()
        {
            return items;
        }

        public T GetById(int id)
        {
            return items.FirstOrDefault(x => x.Id == id);
        }

        public void Update(T item)
        {
            int index = items.FindIndex(x => x.Id == item.Id);

            if (index >= 0)
                items[index] = item;
        }

        public void Delete(int id)
        {
            T item = GetById(id);

            if (item != null)
                items.Remove(item);
        }
    }

    // ==========================================
    // 4. FACTORY DESIGN PATTERN
    // ==========================================

    public abstract class Shipment
    {
        public int ShipmentId { get; set; }
        public int OrderId { get; set; }
        public string Status { get; set; } = "Created";

        public abstract void Deliver();
    }

    public class StandardShipment : Shipment
    {
        public override void Deliver()
        {
            Console.WriteLine("Standard shipment created.");
            Console.WriteLine("Estimated delivery: 5-7 days.");
        }
    }

    public class ExpressShipment : Shipment
    {
        public override void Deliver()
        {
            Console.WriteLine("Express shipment created.");
            Console.WriteLine("Estimated delivery: 1-2 days.");
        }
    }

    public class InternationalShipment : Shipment
    {
        public override void Deliver()
        {
            Console.WriteLine("International shipment created.");
            Console.WriteLine("Estimated delivery: 7-15 days.");
        }
    }

    public class ShipmentFactory
    {
        public static Shipment CreateShipment(string type)
        {
            switch (type.ToLower())
            {
                case "standard":
                    return new StandardShipment();

                case "express":
                    return new ExpressShipment();

                case "international":
                    return new InternationalShipment();

                default:
                    throw new ArgumentException("Invalid shipment type!");
            }
        }
    }

    // ==========================================
    // 5. MAIN PROGRAM
    // ==========================================

    internal class Program
    {
        static IRepository<Supplier> supplierRepo =
            new Repository<Supplier>();

        static IRepository<Product> productRepo =
            new Repository<Product>();

        static IRepository<PurchaseOrder> orderRepo =
            new Repository<PurchaseOrder>();

        static List<Shipment> shipments = new List<Shipment>();

        static int nextShipmentId = 1;

        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.Clear();

                Console.WriteLine("==========================================");
                Console.WriteLine("       SUPPLY CHAIN MANAGEMENT SYSTEM");
                Console.WriteLine("==========================================");

                Console.WriteLine("1. Supplier Management");
                Console.WriteLine("2. Product Management");
                Console.WriteLine("3. Inventory Management");
                Console.WriteLine("4. Purchase Order Management");
                Console.WriteLine("5. Shipment Management");
                Console.WriteLine("6. Delivery Tracking");
                Console.WriteLine("7. Generate Reports");
                Console.WriteLine("8. Exit");

                Console.WriteLine("==========================================");

                choice = ReadInt("Enter Your Choice: ");

                switch (choice)
                {
                    case 1:
                        SupplierMenu();
                        break;

                    case 2:
                        ProductMenu();
                        break;

                    case 3:
                        InventoryMenu();
                        break;

                    case 4:
                        PurchaseOrderMenu();
                        break;

                    case 5:
                        ShipmentMenu();
                        break;

                    case 6:
                        DeliveryTracking();
                        break;

                    case 7:
                        GenerateReports();
                        break;

                    case 8:
                        Console.WriteLine("Thank you for using SCMS!");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice!");
                        Pause();
                        break;
                }

            } while (choice != 8);
        }

        // ==========================================
        // 6. SUPPLIER MANAGEMENT
        // ==========================================

        static void SupplierMenu()
        {
            Console.Clear();

            Console.WriteLine("===== SUPPLIER MANAGEMENT =====");
            Console.WriteLine("1. Add Supplier");
            Console.WriteLine("2. View Suppliers");
            Console.WriteLine("3. Delete Supplier");

            int choice = ReadInt("Enter Choice: ");

            switch (choice)
            {
                case 1:
                    Supplier supplier = new Supplier();

                    supplier.Id = ReadInt("Supplier ID: ");

                    Console.Write("Supplier Name: ");
                    supplier.Name = Console.ReadLine() ?? "";

                    Console.Write("Phone: ");
                    supplier.Phone = Console.ReadLine() ?? "";

                    Console.Write("Address: ");
                    supplier.Address = Console.ReadLine() ?? "";

                    try
                    {
                        supplierRepo.Add(supplier);
                        Console.WriteLine("Supplier Added Successfully!");
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case 2:
                    foreach (var s in supplierRepo.GetAll())
                        Console.WriteLine(s);
                    break;

                case 3:
                    int id = ReadInt("Enter Supplier ID: ");

                    if (supplierRepo.GetById(id) == null)
                    {
                        Console.WriteLine("Supplier not found!");
                    }
                    else if (productRepo.GetAll().Any(p => p.SupplierId == id))
                    {
                        Console.WriteLine("Cannot delete: supplier has products.");
                    }
                    else
                    {
                        supplierRepo.Delete(id);
                        Console.WriteLine("Supplier Deleted!");
                    }
                    break;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }

            Pause();
        }

        // ==========================================
        // 7. PRODUCT MANAGEMENT
        // ==========================================

        static void ProductMenu()
        {
            Console.Clear();

            Console.WriteLine("===== PRODUCT MANAGEMENT =====");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View Products");
            Console.WriteLine("3. Update Product");
            Console.WriteLine("4. Delete Product");

            int choice = ReadInt("Enter Choice: ");

            switch (choice)
            {
                case 1:
                    Product product = new Product();

                    product.Id = ReadInt("Product ID: ");

                    Console.Write("Product Name: ");
                    product.Name = Console.ReadLine() ?? "";

                    product.Price = ReadDecimal("Product Price: ");
                    product.StockQuantity = ReadInt("Stock Quantity: ");
                    product.SupplierId = ReadInt("Supplier ID: ");

                    if (product.Price < 0 || product.StockQuantity < 0)
                    {
                        Console.WriteLine("Price and stock cannot be negative.");
                        break;
                    }

                    if (supplierRepo.GetById(product.SupplierId) == null)
                    {
                        Console.WriteLine("Supplier does not exist!");
                        break;
                    }

                    try
                    {
                        productRepo.Add(product);
                        Console.WriteLine("Product Added Successfully!");
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case 2:
                    ViewProducts();
                    break;

                case 3:
                    int updateId = ReadInt("Enter Product ID: ");
                    Product existing = productRepo.GetById(updateId);

                    if (existing == null)
                    {
                        Console.WriteLine("Product not found!");
                        break;
                    }

                    Console.Write("New Product Name: ");
                    existing.Name = Console.ReadLine() ?? "";

                    decimal newPrice = ReadDecimal("New Price: ");

                    if (newPrice < 0)
                    {
                        Console.WriteLine("Price cannot be negative.");
                        break;
                    }

                    existing.Price = newPrice;
                    productRepo.Update(existing);

                    Console.WriteLine("Product Updated Successfully!");
                    break;

                case 4:
                    int deleteId = ReadInt("Enter Product ID: ");

                    if (orderRepo.GetAll().Any(o => o.ProductId == deleteId))
                    {
                        Console.WriteLine("Cannot delete product linked to orders.");
                    }
                    else if (productRepo.GetById(deleteId) == null)
                    {
                        Console.WriteLine("Product not found!");
                    }
                    else
                    {
                        productRepo.Delete(deleteId);
                        Console.WriteLine("Product Deleted!");
                    }
                    break;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }

            Pause();
        }

        static void ViewProducts()
        {
            Console.WriteLine("\n===== PRODUCT LIST =====");

            foreach (var p in productRepo.GetAll())
                Console.WriteLine(p);
        }

        // ==========================================
        // 8. INVENTORY MANAGEMENT
        // ==========================================

        static void InventoryMenu()
        {
            Console.Clear();

            Console.WriteLine("===== INVENTORY MANAGEMENT =====");
            Console.WriteLine("1. View Inventory");
            Console.WriteLine("2. Add Stock");
            Console.WriteLine("3. Remove Stock");

            int choice = ReadInt("Enter Choice: ");

            int id;
            int quantity;

            switch (choice)
            {
                case 1:
                    ViewProducts();
                    break;

                case 2:
                    id = ReadInt("Product ID: ");
                    quantity = ReadInt("Quantity to Add: ");

                    Product product = productRepo.GetById(id);

                    if (product == null || quantity <= 0)
                    {
                        Console.WriteLine("Invalid product or quantity!");
                        break;
                    }

                    product.StockQuantity += quantity;
                    productRepo.Update(product);

                    Console.WriteLine("Stock Added Successfully!");
                    break;

                case 3:
                    id = ReadInt("Product ID: ");
                    quantity = ReadInt("Quantity to Remove: ");

                    Product item = productRepo.GetById(id);

                    if (item == null || quantity <= 0)
                    {
                        Console.WriteLine("Invalid product or quantity!");
                        break;
                    }

                    if (item.StockQuantity < quantity)
                    {
                        Console.WriteLine("Insufficient Stock!");
                        break;
                    }

                    item.StockQuantity -= quantity;
                    productRepo.Update(item);

                    Console.WriteLine("Stock Removed Successfully!");
                    break;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }

            Pause();
        }

        // ==========================================
        // 9. PURCHASE ORDER MANAGEMENT
        // ==========================================

        static void PurchaseOrderMenu()
        {
            Console.Clear();

            Console.WriteLine("===== PURCHASE ORDER MANAGEMENT =====");
            Console.WriteLine("1. Create Purchase Order");
            Console.WriteLine("2. View Purchase Orders");
            Console.WriteLine("3. Receive Purchase Order");

            int choice = ReadInt("Enter Choice: ");

            switch (choice)
            {
                case 1:
                    PurchaseOrder order = new PurchaseOrder();

                    order.Id = ReadInt("Order ID: ");
                    order.ProductId = ReadInt("Product ID: ");
                    order.Quantity = ReadInt("Order Quantity: ");

                    Product product = productRepo.GetById(order.ProductId);

                    if (product == null || order.Quantity <= 0)
                    {
                        Console.WriteLine("Invalid product or quantity!");
                        break;
                    }

                    order.TotalAmount = product.Price * order.Quantity;
                    order.Status = "Pending";

                    try
                    {
                        orderRepo.Add(order);
                        Console.WriteLine("Purchase Order Created!");
                        Console.WriteLine($"Total Amount: {order.TotalAmount:C}");
                    }
                    catch (InvalidOperationException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;

                case 2:
                    foreach (var o in orderRepo.GetAll())
                        Console.WriteLine(o);
                    break;

                case 3:
                    int orderId = ReadInt("Enter Order ID: ");

                    PurchaseOrder existingOrder =
                        orderRepo.GetById(orderId);

                    if (existingOrder == null)
                    {
                        Console.WriteLine("Order not found!");
                        break;
                    }

                    if (existingOrder.Status != "Pending")
                    {
                        Console.WriteLine("Order has already been processed!");
                        break;
                    }

                    Product orderedProduct =
                        productRepo.GetById(existingOrder.ProductId);

                    if (orderedProduct == null)
                    {
                        Console.WriteLine("Product not found!");
                        break;
                    }

                    orderedProduct.StockQuantity += existingOrder.Quantity;
                    productRepo.Update(orderedProduct);

                    existingOrder.Status = "Received";
                    orderRepo.Update(existingOrder);

                    Console.WriteLine("Purchase Order Received!");
                    Console.WriteLine("Inventory Updated!");
                    break;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }

            Pause();
        }

        // ==========================================
        // 10. SHIPMENT MANAGEMENT - FACTORY
        // ==========================================

        static void ShipmentMenu()
        {
            Console.Clear();

            Console.WriteLine("===== SHIPMENT MANAGEMENT =====");
            Console.WriteLine("1. Create Standard Shipment");
            Console.WriteLine("2. Create Express Shipment");
            Console.WriteLine("3. Create International Shipment");

            int choice = ReadInt("Enter Choice: ");

            string type = "";

            switch (choice)
            {
                case 1:
                    type = "standard";
                    break;

                case 2:
                    type = "express";
                    break;

                case 3:
                    type = "international";
                    break;

                default:
                    Console.WriteLine("Invalid Choice!");
                    Pause();
                    return;
            }

            int orderId = ReadInt("Enter Purchase Order ID: ");

            PurchaseOrder order = orderRepo.GetById(orderId);

            if (order == null || order.Status != "Received")
            {
                Console.WriteLine("Order not found or not yet received!");
                Pause();
                return;
            }

            try
            {
                Shipment shipment =
                    ShipmentFactory.CreateShipment(type);

                shipment.ShipmentId = nextShipmentId++;
                shipment.OrderId = orderId;

                shipments.Add(shipment);

                shipment.Deliver();

                Console.WriteLine("Shipment ID: " + shipment.ShipmentId);
                Console.WriteLine("Shipment Created Successfully!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Pause();
        }

        // ==========================================
        // 11. DELIVERY TRACKING
        // ==========================================

        static void DeliveryTracking()
        {
            Console.Clear();

            Console.WriteLine("===== DELIVERY TRACKING =====");

            if (shipments.Count == 0)
            {
                Console.WriteLine("No Shipments Available!");
                Pause();
                return;
            }

            foreach (var s in shipments)
            {
                Console.WriteLine(
                    $"Shipment ID: {s.ShipmentId}, " +
                    $"Order ID: {s.OrderId}, Status: {s.Status}");
            }

            Console.WriteLine("\n1. Update Shipment Status");
            Console.WriteLine("2. Back");

            int choice = ReadInt("Enter Choice: ");

            if (choice == 1)
            {
                int id = ReadInt("Enter Shipment ID: ");

                Shipment shipment =
                    shipments.FirstOrDefault(s => s.ShipmentId == id);

                if (shipment == null)
                {
                    Console.WriteLine("Shipment Not Found!");
                }
                else
                {
                    Console.WriteLine("1. In Transit");
                    Console.WriteLine("2. Delivered");

                    int status = ReadInt("Select Status: ");

                    if (status == 1)
                    {
                        shipment.Status = "In Transit";
                        Console.WriteLine("Status Updated!");
                    }
                    else if (status == 2)
                    {
                        shipment.Status = "Delivered";
                        Console.WriteLine("Delivery Completed!");
                    }
                    else
                    {
                        Console.WriteLine("Invalid Status!");
                    }
                }
            }

            Pause();
        }

        // ==========================================
        // 12. REPORT GENERATION
        // ==========================================

        static void GenerateReports()
        {
            Console.Clear();

            Console.WriteLine("===== SUPPLY CHAIN REPORTS =====");

            Console.WriteLine("Total Suppliers: " +
                supplierRepo.GetAll().Count);

            Console.WriteLine("Total Products: " +
                productRepo.GetAll().Count);

            Console.WriteLine("Total Purchase Orders: " +
                orderRepo.GetAll().Count);

            Console.WriteLine("Total Shipments: " +
                shipments.Count);

            Console.WriteLine("Total Stock: " +
                productRepo.GetAll().Sum(p => p.StockQuantity));

            Console.WriteLine("Total Inventory Value: " +
                productRepo.GetAll().Sum(
                    p => p.Price * p.StockQuantity).ToString("C"));

            Console.WriteLine("\nLow Stock Products:");

            foreach (var p in productRepo.GetAll()
                         .Where(p => p.StockQuantity < 10))
            {
                Console.WriteLine(p.Name + " - " + p.StockQuantity);
            }

            Pause();
        }

        // ==========================================
        // 13. INPUT HELPER METHODS
        // ==========================================

        static int ReadInt(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Please enter a valid number!");
            }
        }

        static decimal ReadDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Please enter a valid amount!");
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
