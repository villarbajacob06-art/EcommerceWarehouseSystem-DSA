using System;
using System.Diagnostics;
using WarehouseLogistics.DataStructures;
using WarehouseLogistics.Models;

namespace WarehouseLogistics
{
    class Program
    {
        // Core Warehouse Data Structures
        private static CustomSet<string> _mainWarehouseSkus = new CustomSet<string>();
        private static CustomSet<string> _partnerWarehouseSkus = new CustomSet<string>();
        private static CustomPriorityQueue<Order> _expressDispatchQueue = new CustomPriorityQueue<Order>();
        private static CustomQueue<Order> _standardPackagingLine = new CustomQueue<Order>();
        private static CustomStack<Order> _deliveryTruckStack = new CustomStack<Order>();
        private static CustomMap<string, CustomerDetails> _orderCustomerMap = new CustomMap<string, CustomerDetails>(capacity: 8);

        static void Main(string[] args)
        {
            SeedInitialData();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=================================================================");
                Console.WriteLine("   E-COMMERCE ORDER FULFILLMENT & WAREHOUSE LOGISTICS SYSTEM");
                Console.WriteLine("=================================================================");
                Console.WriteLine("1. Register New Product SKU (Set ADT)");
                Console.WriteLine("2. Compare Warehouse Inventories: Union / Intersection / Diff (Set ADT)");
                Console.WriteLine("3. Place New Customer Order (Map + Priority Queue / Standard Queue)");
                Console.WriteLine("4. Process Next Order & Load onto Delivery Truck (PQ/Queue -> Stack)");
                Console.WriteLine("5. Unload Top Package at Delivery Stop (Stack Pop - LIFO)");
                Console.WriteLine("6. Lookup Customer & Shipping Details by Order ID (Map ADT)");
                Console.WriteLine("7. View All Warehouse Queues, Truck Stack & Hash Buckets");
                Console.WriteLine("8. Run Performance Profiler (Iterative vs. Recursive Benchmark)");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1": RegisterSku(); break;
                        case "2": CompareWarehouseSets(); break;
                        case "3": PlaceNewOrder(); break;
                        case "4": ProcessAndLoadOrder(); break;
                        case "5": UnloadTruckPackage(); break;
                        case "6": LookupCustomerByOrderId(); break;
                        case "7": ViewSystemState(); break;
                        case "8": RunBenchmarkProfiler(); break;
                        case "0": running = false; break;
                        default: Console.WriteLine("Invalid selection. Please try again."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[SYSTEM GUARD ERROR]: {ex.Message}");
                }
            }
        }

        private static void SeedInitialData()
        {
            // Seed Product SKUs
            _mainWarehouseSkus.Add("SKU-LAPTOP-01");
            _mainWarehouseSkus.Add("SKU-MOUSE-02");
            _mainWarehouseSkus.Add("SKU-MONITOR-03");
            _mainWarehouseSkus.Add("SKU-KEYBOARD-04");

            _partnerWarehouseSkus.Add("SKU-MONITOR-03");
            _partnerWarehouseSkus.Add("SKU-KEYBOARD-04");
            _partnerWarehouseSkus.Add("SKU-WEBCAM-05");

            // Seed Sample Orders (Demonstrates Map collision handling with 8 buckets)
            CreateOrderInternal("ORD-1001", "SKU-LAPTOP-01", 1, OrderPriority.VIP,
                new CustomerDetails("Juan Dela Cruz", "123 Rizal St, Davao City", "0917-111-2222"));
            CreateOrderInternal("ORD-1002", "SKU-MOUSE-02", 2, OrderPriority.Standard,
                new CustomerDetails("Maria Santos", "45 Bonifacio Ave, Makati", "0918-333-4444"));
            CreateOrderInternal("ORD-1003", "SKU-MONITOR-03", 1, OrderPriority.Express,
                new CustomerDetails("Carlos Reyes", "78 Mabini Blvd, Cebu City", "0919-555-6666"));
        }

        private static void CreateOrderInternal(string orderId, string sku, int qty, OrderPriority priority, CustomerDetails customer)
        {
            if (!_mainWarehouseSkus.Contains(sku))
                throw new InvalidOperationException($"SKU '{sku}' does not exist in warehouse registry.");

            if (_orderCustomerMap.ContainsKey(orderId))
                throw new InvalidOperationException($"Order ID '{orderId}' already exists.");

            Order newOrder = new Order(orderId, sku, qty, priority);
            _orderCustomerMap.Put(orderId, customer);

            if (priority == OrderPriority.VIP || priority == OrderPriority.Express)
            {
                newOrder.Status = "Queued (Express/VIP Dispatch)";
                _expressDispatchQueue.Enqueue(newOrder, (int)priority);
            }
            else
            {
                newOrder.Status = "Queued (Standard Packaging)";
                _standardPackagingLine.Enqueue(newOrder);
            }
        }

        private static void RegisterSku()
        {
            Console.Write("Enter new Product SKU (e.g., SKU-HEADSET-06): ");
            string sku = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (string.IsNullOrEmpty(sku))
            {
                Console.WriteLine("SKU cannot be empty.");
                return;
            }

            bool added = _mainWarehouseSkus.Add(sku);
            Console.WriteLine(added
                ? $"Success: '{sku}' registered in Main Warehouse Set."
                : $"Rejected: '{sku}' already exists (Set enforces uniqueness).");
        }

        private static void CompareWarehouseSets()
        {
            Console.Write("Main Warehouse SKUs:    ");
            _mainWarehouseSkus.DisplayAll();
            Console.Write("Partner Warehouse SKUs: ");
            _partnerWarehouseSkus.DisplayAll();

            Console.Write("\nUnion (All Available SKUs):        ");
            _mainWarehouseSkus.Union(_partnerWarehouseSkus).DisplayAll();

            Console.Write("Intersection (Shared SKUs):        ");
            _mainWarehouseSkus.Intersection(_partnerWarehouseSkus).DisplayAll();

            Console.Write("Difference (Exclusive to Main):    ");
            _mainWarehouseSkus.Difference(_partnerWarehouseSkus).DisplayAll();
        }

        private static void PlaceNewOrder()
        {
            Console.Write("Order ID (e.g., ORD-1004): ");
            string orderId = (Console.ReadLine() ?? "").Trim().ToUpper();

            Console.Write("Product SKU: ");
            string sku = (Console.ReadLine() ?? "").Trim().ToUpper();

            Console.Write("Quantity: ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0)
            {
                Console.WriteLine("Invalid quantity.");
                return;
            }

            Console.Write("Priority (1 = Standard, 2 = Express, 3 = VIP): ");
            if (!int.TryParse(Console.ReadLine(), out int pVal) || pVal < 1 || pVal > 3)
            {
                Console.WriteLine("Invalid priority selection.");
                return;
            }

            Console.Write("Customer Full Name: ");
            string name = Console.ReadLine() ?? "";
            Console.Write("Shipping Address: ");
            string address = Console.ReadLine() ?? "";
            Console.Write("Contact Number: ");
            string contact = Console.ReadLine() ?? "";

            CustomerDetails customer = new CustomerDetails(name, address, contact);
            CreateOrderInternal(orderId, sku, qty, (OrderPriority)pVal, customer);
            Console.WriteLine($"Order '{orderId}' successfully placed and routed!");
        }

        private static void ProcessAndLoadOrder()
        {
            Order processedOrder;

            // Express/VIP Priority Queue always takes precedence over Standard Queue
            if (!_expressDispatchQueue.IsEmpty)
            {
                processedOrder = _expressDispatchQueue.Dequeue();
                Console.WriteLine($"[PRIORITY DISPATCH] Extracted {processedOrder.Priority} order: {processedOrder.OrderId}");
            }
            else if (!_standardPackagingLine.IsEmpty)
            {
                processedOrder = _standardPackagingLine.Dequeue();
                Console.WriteLine($"[STANDARD LINE] Packaged FIFO order: {processedOrder.OrderId}");
            }
            else
            {
                Console.WriteLine("No pending orders in either queue to process.");
                return;
            }

            processedOrder.Status = "Loaded on Delivery Truck";
            _deliveryTruckStack.Push(processedOrder);
            Console.WriteLine($"-> Pushed {processedOrder.OrderId} onto Delivery Truck Stack (LIFO).");
        }

        private static void UnloadTruckPackage()
        {
            Order deliveredOrder = _deliveryTruckStack.Pop();
            deliveredOrder.Status = "Delivered";
            CustomerDetails customer = _orderCustomerMap.Get(deliveredOrder.OrderId);

            Console.WriteLine($"[TRUCK UNLOAD - LIFO] Unloaded top package: {deliveredOrder.OrderId}");
            Console.WriteLine($"  Delivered To: {customer}");
        }

        private static void LookupCustomerByOrderId()
        {
            Console.Write("Enter Order ID to lookup: ");
            string orderId = (Console.ReadLine() ?? "").Trim().ToUpper();
            CustomerDetails details = _orderCustomerMap.Get(orderId);
            Console.WriteLine($"Customer Record for {orderId}: {details}");
        }

        private static void ViewSystemState()
        {
            Console.WriteLine("1. Express/VIP Priority Queue (Max-Heap):");
            _expressDispatchQueue.DisplayAll();

            Console.WriteLine("\n2. Standard Packaging Line (FIFO Queue):");
            _standardPackagingLine.DisplayAll();

            Console.WriteLine("\n3. Delivery Truck Cargo Bay (LIFO Stack - Top unloads first):");
            _deliveryTruckStack.DisplayAll();

            Console.WriteLine("\n4. Order ID -> Customer Map (Hash Table):");
            _orderCustomerMap.DisplayBucketDistribution();
        }

        private static void RunBenchmarkProfiler()
        {
            Console.WriteLine("=== EXECUTION PROFILER: ITERATIVE VS. RECURSIVE HEAPIFY ===");
            int[] testSizes = { 1000, 10000, 50000 };
            Random rand = new Random(42);

            foreach (int n in testSizes)
            {
                CustomPriorityQueue<int> iterPQ = new CustomPriorityQueue<int>(n);
                CustomPriorityQueue<int> recPQ = new CustomPriorityQueue<int>(n);

                for (int i = 0; i < n; i++)
                {
                    int val = rand.Next(1, 100000);
                    iterPQ.Enqueue(val, val);
                    recPQ.Enqueue(val, val);
                }

                // Measure Iterative Dequeue (uses iterative HeapifyDown)
                Stopwatch swIter = Stopwatch.StartNew();
                while (!iterPQ.IsEmpty)
                {
                    iterPQ.Dequeue();
                }
                swIter.Stop();

                // Measure Recursive HeapifyDown passes
                Stopwatch swRec = Stopwatch.StartNew();
                for (int i = 0; i < n; i++)
                {
                    recPQ.RecursiveHeapifyDown(0);
                }
                swRec.Stop();

                Console.WriteLine($"N = {n,6} elements | Iterative Time: {swIter.Elapsed.TotalMilliseconds:F4} ms | Recursive Time: {swRec.Elapsed.TotalMilliseconds:F4} ms");
            }
        }
    }
}