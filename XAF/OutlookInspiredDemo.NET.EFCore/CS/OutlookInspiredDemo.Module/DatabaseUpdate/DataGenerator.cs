using System.Text;
using DevExpress.ExpressApp;
using DevExpress.ExpressApp.Utils;
using DevExpress.XtraRichEdit;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OutlookInspiredDemo.Module.BusinessObjects;

namespace OutlookInspiredDemo.Module.DatabaseUpdate {
    public class DataGenerator : IDisposable {
        private const string customersFolder = "Customers";
        private const string emblemsFolder = "Emblems";
        private const string picturesFolder = "Pictures";
        private readonly IObjectSpace objectSpace;
        private readonly SqlExecutor sqlExecutor;
        private readonly DevExpress.Data.Utils.NonCryptographicRandom random = new DevExpress.Data.Utils.NonCryptographicRandom(0);

        private Dictionary<long, Picture> pictures = new Dictionary<long, Picture>();
        private IList<Emblem> emblems;
        private IList<Probation> probations;
        private IList<Employee> employees;
        private IList<Customer> customers;
        private IList<CustomerStore> customerStores;
        private IList<CustomerEmployee> customerEmployees;
        private IList<EmployeeTask> employeeTasks;
        private IList<Product> products;
        private IList<ProductCatalog> productCatalogs;

        private IList<int> GetUniqueSortedInts(int count, int minValue, int maxValue) {
            var result = new List<int>(count);
            double k = (maxValue - minValue) / (double)count;
            for(int i = 0; i < count; i++) {
                result.Add((int)(i * k) + minValue);
            }
            return result;
        }
        private IList<int> GetSortedInts(int count, int minValue, int maxValue) {
            var result = new List<int>();
            for(int i = 0; i < count; i++) {
                result.Add(random.Next(minValue, maxValue + 1));
            }
            result.Sort();
            return result;
        }
        private bool GetRandomBool() {
            return random.Next(0, 1 + 1) == 1;
        }
        private T GetRandomEnumValue<T>() where T : struct, Enum {
            var values = Enum.GetValues(typeof(T));
            return (T)values.GetValue(random.Next(values.Length));

        }
        private string GetRandomString(IList<string> list) {
            return list[random.Next(list.Count)];
        }
        private string GetStringByIndex(IList<string> list, int index) {
            if(list == null || list.Count == 0)
                throw new ArgumentException("List cannot be null or empty.");
            var normalizedIndex = index % list.Count;
            return list[normalizedIndex];
        }
        private byte[] GetResourceFileData(string filePath) {
            var assembly = GetType().Assembly;
            string rootNamespace = typeof(OutlookInspiredModule).Namespace;
            var stream = assembly.GetManifestResourceStream($"{rootNamespace}.{filePath}");
            return Updater.Bytes(stream);
        }
        private byte[] GetPdfFileData(int pdfFileIndex) {
            string pdfFileName = $"{(pdfFileIndex + 1).ToString("000")}.pdf";
#pragma warning disable DX0025 // A manifest resource name, not a file path
            return GetResourceFileData($"Resources.Catalogs.{pdfFileName}");
#pragma warning restore DX0025
        }
        private Picture GetPicture(long? idInt64) {
            Picture result = null;
            if(idInt64.HasValue) {
                pictures.TryGetValue(idInt64.Value, out result);
            }
            return result;
        }
        private Probation GetRandomProbation() {
            return probations[random.Next(probations.Count)];
        }
        private Employee GetRandomEmployee() {
            return employees[random.Next(employees.Count)];
        }
        private Employee GetEmployeeById(int index) {
            if(employees == null || employees.Count == 0)
                throw new ArgumentException("List cannot be null or empty.");
            var normalizedIndex = index % employees.Count;
            return employees[normalizedIndex];
        }
        private Customer GetRandomCustomer() {
            return customers[random.Next(customers.Count)];
        }
        private CustomerStore GetRandomCustomerStore() {
            return customerStores[random.Next(customerStores.Count)];
        }
        private CustomerEmployee GetRandomCustomerEmployee() {
            return customerEmployees[random.Next(customerEmployees.Count)];
        }
        private EmployeeTask GetRandomEmployeeTask() {
            return employeeTasks[random.Next(employeeTasks.Count)];
        }
        private Product GetRandomProduct() {
            return products[random.Next(products.Count)];
        }
        private ProductCatalog GetRandomProductCatalog() {
            return productCatalogs[random.Next(productCatalogs.Count)];
        }

        private Guid CreateState(
            string longName, StateEnum shortName
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("States",
                ("ID", id),
                ("LongName", longName),
                ("ShortName", (int)shortName),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreatePicture(
            long id, byte[] data
        ) {
            Guid key = Guid.NewGuid();
            sqlExecutor.AddInsert("Pictures",
                ("ID", key),
                ("IdInt64", id),
                ("Data", data ?? Array.Empty<byte>()),
                ("GCRecord", 0)
            );
            return key;
        }
        private Guid CreateEmblem(
            string cityName
        ) {
            var normalCityName = cityName.Replace(" ", "_");
            var largeImageInfo = ImageLoader.Instance.GetImageInfo($"Emblem_{normalCityName}_L", emblemsFolder);
            var smallImageInfo = ImageLoader.Instance.GetImageInfo($"Emblem_{normalCityName}_S", emblemsFolder);
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("Emblems",
                ("ID", id),
                ("CityName", cityName),
                ("LargeImage", largeImageInfo.ImageBytesFromImage ?? Array.Empty<byte>()),
                ("SmallImage", smallImageInfo.ImageBytesFromImage ?? Array.Empty<byte>()),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateProbation(
            string reason
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("Probations",
                ("ID", id),
                ("Reason", reason),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateEmployee(
            string firstName, string lastName, string birthDate, string email,
            string title, int prefixCode, string homePhone,
            double addressLatitude, double addressLongitude, string address, string city, string zipCode, int stateCode,
            string hireDate, int departmentCode, Probation probationReason, int statusCode, Picture picture
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("Employees",
                ("ID", id),
                ("FirstName", firstName),
                ("LastName", lastName),
                ("BirthDate", DateTime.Parse(birthDate)),
                ("Email", email),
                ("Title", title),
                ("Prefix", prefixCode),
                ("HomePhone", homePhone),
                ("Address", address),
                ("AddressLatitude", addressLatitude),
                ("AddressLongitude", addressLongitude),
                ("City", city),
                ("ZipCode", zipCode),
                ("State", stateCode),
                ("HireDate", DateTime.Parse(hireDate)),
                ("Department", departmentCode),
                ("ProbationReasonID", probationReason.ID),
                ("Status", statusCode),
                ("PictureID", picture?.ID),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateCustomer(
            string name, string homeOfficeLine, string homeOfficeCity,
            string homeOfficeZipCode, int homeOfficeStateCode, string billingAddressLine,
            string billingAddressCity, string billingAddressZipCode, int billingAddressStateCode,
            double billingAddressLatitude, double billingAddressLongitude, string phone, string fax, string website,
            string profile, decimal annualRevenue, int TotalStores, int TotalEmployees, int statusCode
        ) {
            var logoImageInfo = ImageLoader.Instance.GetImageInfo($"Customer_{name.Replace(" ", "_")}", customersFolder);
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("Customers",
                ("ID", id),
                ("Name", name),
                ("HomeOfficeLine", homeOfficeLine),
                ("HomeOfficeCity", homeOfficeCity),
                ("HomeOfficeZipCode", homeOfficeZipCode),
                ("HomeOfficeState", homeOfficeStateCode),
                ("HomeOfficeLatitude", 0.0),
                ("HomeOfficeLongitude", 0.0),
                ("BillingAddressLine", billingAddressLine),
                ("BillingAddressCity", billingAddressCity),
                ("BillingAddressZipCode", billingAddressZipCode),
                ("BillingAddressState", billingAddressStateCode),
                ("BillingAddressLatitude", billingAddressLatitude),
                ("BillingAddressLongitude", billingAddressLongitude),
                ("Phone", phone),
                ("Fax", fax),
                ("Website", website),
                ("Profile", profile),
                ("Logo", logoImageInfo.ImageBytesFromImage ?? Array.Empty<byte>()),
                ("AnnualRevenue", annualRevenue),
                ("Status", statusCode),
                ("TotalStores", 0),
                ("TotalEmployees", 0),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateCustomerEmployee(
            string firstName, string lastName, int prefixCode, string mobilePhone, string email, Picture picture,
            Customer customer, CustomerStore customerStore, string position, bool isPurchaseAuthority
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("CustomerEmployees",
                ("ID", id),
                ("FirstName", firstName),
                ("LastName", lastName),
                ("Prefix", prefixCode),
                ("MobilePhone", mobilePhone),
                ("Email", email),
                ("Position", position),
                ("IsPurchaseAuthority", isPurchaseAuthority),
                ("CustomerID", customer.ID),
                ("CustomerStoreID", customerStore.ID),
                ("PictureID", picture?.ID),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateCustomerStore(
            string line, string city, int stateCode, string zipCode,
            double latitude, double longitude, Customer customer, string phone, string fax,
            int totalEmployees, int squereFootage, decimal annualSales, Emblem emblem, string location
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("CustomerStores",
                ("ID", id),
                ("Line", line),
                ("City", city),
                ("State", stateCode),
                ("ZipCode", zipCode),
                ("Latitude", latitude),
                ("Longitude", longitude),
                ("CustomerID", customer.ID),
                ("Phone", phone),
                ("Fax", fax),
                ("TotalEmployees", totalEmployees),
                ("SquereFootage", squereFootage),
                ("AnnualSales", annualSales),
                ("EmblemID", emblem.ID),
                ("Location", location),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateEvaluation(
            string subject, Employee manager, Employee employee, DateTime startOn, int rating, string description
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("Evaluations",
                ("ID", id),
                ("Subject", subject),
                ("ManagerID", manager.ID),
                ("EmployeeID", employee.ID),
                ("StartOn", startOn),
                ("EndOn", startOn.AddHours(1)),
                ("Rating", rating),
                ("Description", description),
                ("ColorInt", -1),
                ("Status", 0),
                ("Type", 0),
                ("Location", ""),
                ("Label", 0),
                ("Raise", 1),
                ("Bonus", 1),
                ("RecurrenceInfoXml", null),
                ("AllDay", false),
                ("IdInt64", 0)
            );
            return id;
        }
        private Guid CreateProduct(
            string name, string productionStart, byte available, Employee support, Employee engineer,
            int? currentInventory, int backorder, int manufacturing, Picture primaryImage, decimal cost,
            decimal salePrice, decimal retailPrice, double weight, double consumerRating, ProductCategory category
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("Products",
                ("ID", id),
                ("Name", name),
                ("ProductionStart", string.IsNullOrEmpty(productionStart) ? DateTime.MinValue : DateTime.Parse(productionStart)),
                ("Available", (available == 1)),
                ("Image", primaryImage.Data ?? Array.Empty<byte>()),
                ("SupportID", support.ID),
                ("EngineerID", engineer.ID),
                ("CurrentInventory", currentInventory),
                ("Backorder", backorder),
                ("Manufacturing", manufacturing),
                ("PrimaryImageID", primaryImage.ID),
                ("Cost", cost),
                ("SalePrice", salePrice),
                ("RetailPrice", retailPrice),
                ("Weight", weight),
                ("ConsumerRating", consumerRating),
                ("Category", category),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateProductCatalog(
            Product product, byte[] pdf
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("ProductCatalogs",
                ("ID", id),
                ("ProductID", product.ID),
                ("PDF", pdf ?? Array.Empty<byte>()),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateProductImage(
            Product product, Picture picture
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("ProductImages",
                ("ID", id),
                ("ProductID", product.ID),
                ("PictureID", picture.ID),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateEmployeeTask(
            string subject, string description,
            DateTime startDate, DateTime dueDate, EmployeeTaskStatus status, EmployeeTaskPriority priority,
            bool reminder, DateTime reminderDateTime, Employee assignedEmployee, Employee owner,
            CustomerEmployee customerEmployee, EmployeeTaskFollowUp followUp, bool isPrivate, string category,
            bool attachedCollectionsChanged, int completion
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("EmployeeTasks",
                ("ID", id),
                ("Subject", subject),
                ("Description", description),
                ("StartDate", startDate),
                ("DueDate", dueDate),
                ("Status", status),
                ("Priority", priority),
                ("Reminder", reminder),
                ("ReminderDateTime", reminderDateTime),
                ("AssignedEmployeeID", assignedEmployee.ID),
                ("OwnerID", owner.ID),
                ("CustomerEmployeeID", customerEmployee.ID),
                ("FollowUp", followUp),
                ("Private", isPrivate),
                ("Category", category),
                ("AttachedCollectionsChanged", attachedCollectionsChanged),
                ("Completion", completion),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateFileData(
            string fileName, byte[] content
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("FileData",
                ("ID", id),
                ("FileName", fileName),
                ("Content", content),
                ("Size", content.Length),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateTaskAttachedFile(
            EmployeeTask employeeTask, Guid fileID
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("TaskAttachedFiles",
                ("ID", id),
                ("EmployeeTaskID", employeeTask.ID),
                ("FileID", fileID),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateCustomerCommunication(
            Employee employee, CustomerEmployee customerEmployee, DateTime date, string type, string purpose
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("CustomerCommunications",
                ("ID", id),
                ("EmployeeID", employee.ID),
                ("CustomerEmployeeID", customerEmployee.ID),
                ("Date", date),
                ("Type", type),
                ("Purpose", purpose),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateOrder(
            string invoiceNumber, DateTime orderDate, OrderShipMethod shipMethod, ShipmentStatus shipmentStatus,
            ShipmentCourier shipmentCourier, Employee employee, Customer customer
        ) {
            Guid id = Guid.NewGuid();
            DateTime? shipDate = (shipmentStatus != ShipmentStatus.Awaiting) ? orderDate.AddDays(1) : null;
            sqlExecutor.AddInsert("Orders",
                ("ID", id),
                ("InvoiceNumber", invoiceNumber),
                ("OrderDate", orderDate),
                ("ShipDate", shipDate),
                ("ShipMethod", (int)shipMethod),
                ("ShipmentStatus", (int)shipmentStatus),
                ("ShipmentCourier", (int)shipmentCourier),
                ("EmployeeID", employee.ID),
                ("CustomerID", customer.ID),
                ("StoreID", customer.CustomerStores[random.Next(customer.CustomerStores.Count)].ID),
                ("ShippingAmount", random.Next(0, 10 + 1) * 25),
                ("SaleAmount", 0),
                ("TotalAmount", 0),
                ("RefundTotal", 0),
                ("PaymentTotal", 0),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateOrderItem(
            Guid orderId, Product product, int productUnits, decimal discountPercentage
        ) {
            Guid id = Guid.NewGuid();
            decimal discount = discountPercentage / 100 * productUnits * product.SalePrice;
            sqlExecutor.AddInsert("OrderItems",
                ("ID", id),
                ("OrderID", orderId),
                ("ProductID", product.ID),
                ("ProductUnits", productUnits),
                ("ProductPrice", product.SalePrice),
                ("Discount", discountPercentage / 100 * productUnits * product.SalePrice),
                ("Total", productUnits * product.SalePrice - discount),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateQuote(
            string number, Customer customer, CustomerStore customerStore, Employee employee, DateTime date, double opportunity
        ) {
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("Quotes",
                ("ID", id),
                ("Number", number),
                ("CustomerID", customer.ID),
                ("CustomerStoreID", customerStore.ID),
                ("EmployeeID", employee.ID),
                ("Date", date),
                ("Opportunity", opportunity),
                ("ShippingAmount", random.Next(0, 10 + 1) * 25),
                ("Total", 0),
                ("SubTotal", 0),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }
        private Guid CreateQuoteItem(
            Guid quoteId, Product product, int productUnits, decimal discountPercentage
        ) {
            decimal discount = discountPercentage / 100 * productUnits * product.SalePrice;
            Guid id = Guid.NewGuid();
            sqlExecutor.AddInsert("QuoteItems",
                ("ID", id),
                ("QuoteID", quoteId),
                ("ProductID", product.ID),
                ("ProductUnits", productUnits),
                ("ProductPrice", product.SalePrice),
                ("Discount", discount),
                ("Total", productUnits * product.SalePrice - discount),
                ("IdInt64", 0),
                ("GCRecord", 0)
            );
            return id;
        }

        private void CreateStates() {
            CreateState("California", StateEnum.CA);
            CreateState("Arkansas", StateEnum.AR);
            CreateState("Alabama", StateEnum.AL);
            CreateState("Alaska", StateEnum.AK);
            CreateState("Arizona", StateEnum.AZ);
            CreateState("Colorado", StateEnum.CO);
            CreateState("Connectictu", StateEnum.CT);
            CreateState("Delaware", StateEnum.DE);
            CreateState("District of Columbia", StateEnum.DC);
            CreateState("Florida", StateEnum.FL);
            CreateState("Georgia", StateEnum.GA);
            CreateState("Hawaii", StateEnum.HI);
            CreateState("Idaho", StateEnum.ID);
            CreateState("Illinois", StateEnum.IL);
            CreateState("Indiana", StateEnum.IN);
            CreateState("Iowa", StateEnum.IA);
            CreateState("Kansas", StateEnum.KS);
            CreateState("Kentucky", StateEnum.KY);
            CreateState("Louisiana", StateEnum.LA);
            CreateState("Maine", StateEnum.ME);
            CreateState("Maryland", StateEnum.MD);
            CreateState("Massachusetts", StateEnum.MA);
            CreateState("Michigan", StateEnum.MI);
            CreateState("Minnesota", StateEnum.MN);
            CreateState("Mississippi", StateEnum.MS);
            CreateState("Missouri", StateEnum.MO);
            CreateState("Montana", StateEnum.MT);
            CreateState("Nebraska", StateEnum.NE);
            CreateState("Nevada", StateEnum.NV);
            CreateState("New Hampshire", StateEnum.NH);
            CreateState("New Jersey", StateEnum.NJ);
            CreateState("New Mexico", StateEnum.NM);
            CreateState("New York", StateEnum.NY);
            CreateState("North Carolina", StateEnum.NC);
            CreateState("Ohio", StateEnum.OH);
            CreateState("Oklahoma", StateEnum.OK);
            CreateState("Oregon", StateEnum.OR);
            CreateState("Pennsylvania", StateEnum.PA);
            CreateState("Rhode Island", StateEnum.RI);
            CreateState("South Carolina", StateEnum.SC);
            CreateState("South Dakota", StateEnum.SD);
            CreateState("Tennessee", StateEnum.TN);
            CreateState("Texas", StateEnum.TX);
            CreateState("Utah", StateEnum.UT);
            CreateState("Vermont", StateEnum.VT);
            CreateState("Virginia", StateEnum.VA);
            CreateState("Washington", StateEnum.WA);
            CreateState("West Virginia", StateEnum.WV);
            CreateState("Wisconsin", StateEnum.WI);
            CreateState("Wyoming", StateEnum.WY);
            CreateState("North Dakota", StateEnum.ND);
            sqlExecutor.CommitChanges();
        }
        private void CreatePictures() {
            for(int i = 0; i < DataGeneratorConsts.PictureCount; i++) {
                var pictureName = $"Picture_{(i + 1):000}";
                var imageInfo = ImageLoader.Instance.GetImageInfo(pictureName, picturesFolder);
                CreatePicture(i + 1, imageInfo.ImageBytesFromImage);
            }
            sqlExecutor.CommitChanges();
            foreach(var picture in objectSpace.GetObjects<Picture>()) {
                pictures[picture.IdInt64] = picture;
            }
        }
        private void CreateEmblems() {
            foreach(var cityName in DataGeneratorConsts.CityNames) {
                CreateEmblem(cityName);
            }
            sqlExecutor.CommitChanges();
            emblems = objectSpace.GetObjects<Emblem>();
        }
        private void CreateProbations() {
            foreach(var probationReason in DataGeneratorConsts.ProbationReasons) {
                CreateProbation(probationReason);
            }
            sqlExecutor.CommitChanges();
            probations = objectSpace.GetObjects<Probation>();
        }
        private void CreateEmployees() {
            CreateEmployee("John", "Heart", "1964-03-16", "jheart@dx-email.com", "CEO", 1, "(213) 555-9208", 34.051115, -118.2497817, "351 S Hill St.", "Los Angeles", "90013", 1, "1995-01-15", 6, GetRandomProbation(), 0, GetPicture(26));
            CreateEmployee("Samantha", "Bright", "1966-05-02", "samanthab@dx-email.com", "COO", 0, "(213) 555-0288", 34.0639086, -118.3556811, "5801 Wilshire Blvd.", "Los Angeles", "90036", 1, "2004-05-24", 6, GetRandomProbation(), 0, GetPicture(40));
            CreateEmployee("Arthur", "Miller", "1972-07-11", "arthurm@dx-email.com", "CTO", 1, "(310) 555-6542", 34.0885366, -118.2081051, "3800 Homer St.", "Los Angeles", "90031", 1, "2007-12-18", 6, GetRandomProbation(), 0, GetPicture(19));
            CreateEmployee("Robert", "Reagan", "1974-09-07", "robertr@dx-email.com", "CMO", 1, "(818) 555-2438", 34.1516075, -118.1609475, "4 Westmoreland Pl.", "Pasadena", "91103", 1, "2002-11-08", 6, GetRandomProbation(), 0, GetPicture(20));
            CreateEmployee("Greta", "Sims", "1977-11-22", "gretas@dx-email.com", "HR Manager", 2, "(818) 555-0976", 34.073842, -118.154944, "1700 S Grandview Dr.", "Alhambra", "91803", 1, "1998-04-23", 5, GetRandomProbation(), 2, GetPicture(49));
            CreateEmployee("Brett", "Wade", "1968-12-01", "brettw@dx-email.com", "IT Manager", 1, "(626) 555-5985", 34.1194475, -118.1275097, "1120 Old Mill Rd.", "San Marino", "91108", 1, "2009-03-06", 7, GetRandomProbation(), 2, GetPicture(17));
            CreateEmployee("Sandra", "Johnson", "1974-11-15", "sandraj@dx-email.com", "Controller", 4, "(562) 555-8272", 33.835705, -118.1938632, "4600 N Virginia Rd.", "Long Beach", "90807", 1, "2005-05-11", 5, GetRandomProbation(), 2, GetPicture(30));
            CreateEmployee("Edward", "Holmes", "1973-07-14", "edwardh@dx-email.com", "Sales Manager", 0, "(310) 555-6098", 34.0344382, -118.6795218, "23200 Pacific Coast Hwy", "Malibu", "90265", 1, "2005-06-19", 1, GetRandomProbation(), 4, GetPicture(24));
            CreateEmployee("Barbara", "Banks", "1979-04-14", "barbarab@dx-email.com", "Support Manager", 4, "(310) 555-9792", 34.0439486, -118.5665755, "17985 Pacific Coast Hwy", "Pacific Palisades", "90272", 1, "2002-08-07", 2, GetRandomProbation(), 4, GetPicture(53));
            CreateEmployee("Kevin", "Carter", "1978-01-09", "kevinc@dx-email.com", "Shipping Manager", 1, "(213) 555-8038", 34.0561683, -118.239439, "424 N Main St.", "Los Angeles", "90012", 1, "2009-08-11", 3, GetRandomProbation(), 0, GetPicture(25));
            CreateEmployee("Cynthia", "Stanwick", "1985-06-05", "cindys@dx-email.com", "HR Assistant", 2, "(818) 555-0828", 34.1799444, -118.2323514, "2211 Bonita Dr.", "Glendale", "91208", 1, "2008-03-24", 5, GetRandomProbation(), 0, GetPicture(48));
            CreateEmployee("Sam", "Hill", "1984-02-17", "sammyh@dx-email.com", "Sales Assistant", 1, "(626) 554-3168", 34.155397, -118.161825, "645 Prospect Crescent", "Pasadena", "91103", 1, "2012-02-01", 1, GetRandomProbation(), 0, GetPicture(16));
            CreateEmployee("David", "Jones", "1983-03-06", "davidj@dx-email.com", "Shipping Assistant", 1, "(626) 555-4422", 34.139214, -118.160146, "391 S Orange Grove Blvd.", "Pasadena", "91184", 1, "2011-04-24", 3, GetRandomProbation(), 0, GetPicture(12));
            CreateEmployee("Victor", "Norris", "1986-07-23", "victorn@dx-email.com", "Shipping Assistant", 1, "(213) 555-2827", 34.0491099, -118.259027, "811 West 7th St.", "Los Angeles", "90017", 1, "2012-07-23", 3, GetRandomProbation(), 0, GetPicture(15));
            CreateEmployee("Mary", "Stern", "1982-04-08", "marys@dx-email.com", "Shipping Assistant", 2, "(818) 555-8375", 34.146931, -118.244654, "113 N Cedar St.", "Glendale", "91206", 1, "2012-08-12", 3, GetRandomProbation(), 0, GetPicture(43));
            CreateEmployee("Robin", "Cosworth", "1981-06-12", "robinc@dx-email.com", "Shipping Assistant", 4, "(818) 555-9266", 34.0565127, -118.2398741, "501 N Main St.", "Los Angeles", "90012", 1, "2012-09-01", 3, GetRandomProbation(), 0, GetPicture(45));
            CreateEmployee("Kelly", "Rodriguez", "1988-05-11", "kellyr@dx-email.com", "Support Assistant", 2, "(818) 555-9792", 34.1826353, -118.2764402, "1601 W Mountain St.", "Glendale", "91201", 1, "2012-10-13", 2, GetRandomProbation(), 0, GetPicture(38));
            CreateEmployee("James", "Anderson", "1987-01-29", "jamesa@dx-email.com", "Support Assistant", 1, "(323) 555-2087", 34.1016178, -118.2950273, "4800 Hollywood Blvd", "Los Angeles", "90027", 1, "2012-10-18", 2, GetRandomProbation(), 0, GetPicture(11));
            CreateEmployee("Anthony", "Remmen", "1986-02-19", "anthonyr@dx-email.com", "Support Assistant", 1, "(310) 555-0009", 33.7301819, -118.2804789, "1542 S Beacon St", "San Pedro", "90731", 1, "2013-01-19", 2, GetRandomProbation(), 0, GetPicture(10));
            CreateEmployee("Olivia", "Peyton", "1981-06-03", "oliviap@dx-email.com", "Sales Assistant", 4, "(310) 555-8247", 33.7069575, -118.2934607, "807 W Paseo Del Mar", "San Pedro", "90731", 1, "2012-05-14", 1, GetRandomProbation(), 0, GetPicture(32));
            CreateEmployee("Taylor", "Riley", "1982-08-14", "taylorr@dx-email.com", "Network Admin", 1, "(310) 555-2134", 34.1275547, -118.3689308, "7776 Torreyson Dr", "West Hollywood", "90046", 1, "2012-04-14", 7, GetRandomProbation(), 0, GetPicture(6));
            CreateEmployee("Amelia", "Harper", "1983-11-19", "ameliah@dx-email.com", "Network Admin", 4, "(213) 555-3792", 34.0471511, -118.2563431, "527 W 7th St", "Los Angeles", "90014", 1, "2011-02-10", 7, GetRandomProbation(), 0, GetPicture(50));
            CreateEmployee("Walter", "Hobbs", "1984-12-24", "wallyh@dx-email.com", "Programmer", 1, "(818) 555-2478", 34.2611965, -118.6149088, "10385 Shadow Oak Dr", "Chatsworth", "91311", 1, "2011-02-17", 7, GetRandomProbation(), 0, GetPicture(8));
            CreateEmployee("Bradley", "Jameson", "1988-10-12", "bradleyj@dx-email.com", "Programmer", 1, "(818) 555-9098", 34.2820242, -118.4430444, "1100 Pico St", "San Fernando", "91340", 1, "2011-03-02", 7, GetRandomProbation(), 0, GetPicture(4));
            CreateEmployee("Karen", "Goodson", "1987-04-26", "kareng@dx-email.com", "Programmer", 3, "(626) 555-0822", 34.111305, -118.169457, "309 Monterey Rd", "South Pasadena", "91030", 1, "2011-03-14", 7, GetRandomProbation(), 0, GetPicture(47));
            CreateEmployee("Marcus", "Orbison", "1982-03-02", "marcuso@dx-email.com", "Travel Coordinator", 1, "(213) 555-2608", 34.0565127, -118.2398741, "501 N Main St", "Los Angeles", "90012", 1, "2005-05-19", 5, GetRandomProbation(), 0, GetPicture(5));
            CreateEmployee("Sandra", "Bright", "1983-09-11", "sandrab@dx-email.com", "Benefits Coordinator", 2, "(818) 555-5072", 34.2498568, -118.2977556, "7570 McGroarty Ter", "Tujunga", "91042", 1, "2005-06-04", 5, GetRandomProbation(), 0, GetPicture(33));
            CreateEmployee("Morgan", "Kennedy", "1984-07-17", "morgank@dx-email.com", "Graphic Designer", 4, "(818) 555-3973", 34.1430553, -118.3756193, "11222 Dilling St", "San Fernando Valley", "91604", 1, "2012-01-11", 7, GetRandomProbation(), 0, GetPicture(36));
            CreateEmployee("Violet", "Bailey", "1985-06-10", "violetb@dx-email.com", "Jr Graphic Designer", 2, "(818) 555-3085", 34.2012033, -118.2098407, "1418 Descanso Dr", "La Canada", "91011", 1, "2012-01-19", 7, GetRandomProbation(), 0, GetPicture(37));
            CreateEmployee("Kent", "Samuelson", "1972-09-11", "kents@dx-email.com", "Ombudsman", 0, "(562) 555-9248", 33.9409565, -118.0757912, "12100 Mora Dr", "Santa Fe Springs", "90670", 1, "2009-04-22", 5, GetRandomProbation(), 0, GetPicture(18));
            CreateEmployee("Natalie", "Maguirre", "1977-10-07", "nataliem@dx-email.com", "Trainer", 4, "(562) 555-2829", 33.7768827, -118.1070373, "6400 E Bixby Hill Rd", "Long Beach", "90815", 1, "2008-06-19", 2, GetRandomProbation(), 0, GetPicture(34));
            CreateEmployee("Bart", "Arnaz", "1979-11-01", "barta@dx-email.com", "Director of Engineering", 1, "(714) 555-6629", 33.7298215, -117.7854806, "13109 Old Myford Rd", "Irvine", "92602", 1, "2008-06-29", 4, GetRandomProbation(), 0, GetPicture(22));
            CreateEmployee("Leah", "Simpson", "1983-04-19", "leahs@dx-email.com", "Test Coordinator", 4, "(562) 555-7372", 33.979314, -118.041202, "6755 Newlin Ave", "Whittier", "90601", 1, "2009-02-14", 4, GetRandomProbation(), 0, GetPicture(42));
            CreateEmployee("Arnold", "Schwartz", "1985-02-28", "arnolds@dx-email.com", "Engineer", 1, "(714) 555-1834", 33.9132511, -117.9024872, "125 W Elm St", "Brea", "92821", 1, "2009-02-19", 4, GetRandomProbation(), 0, GetPicture(13));
            CreateEmployee("William", "Zimmer", "1986-06-16", "williamz@dx-email.com", "Engineer", 1, "(909) 555-8268", 34.0383713, -117.1738961, "1325 Prospect Dr", "Redlands", "92373", 1, "2009-01-15", 4, GetRandomProbation(), 0, GetPicture(null));
            CreateEmployee("Samantha", "Piper", "1984-12-01", "samanthap@dx-email.com", "Engineer", 2, "(323) 555-8338", 34.0937226, -118.2071139, "200 E Ave 43", "Los Angeles", "90031", 1, "2008-01-22", 4, GetRandomProbation(), 0, GetPicture(44));
            CreateEmployee("Margaret", "Boxter", "1987-11-22", "margaretb@dx-email.com", "Engineer", 4, "(714) 555-0827", 33.7207429, -117.9106923, "3101 W Harvard St", "Santa Ana", "92704", 1, "2009-03-01", 4, GetRandomProbation(), 0, GetPicture(41));
            CreateEmployee("Terry", "Bradley", "1984-01-09", "terryb@dx-email.com", "QA Engineer", 1, "(805) 555-1882", 34.279458, -118.704647, "4595 Cochran St", "Simi Valley", "93063", 1, "2007-10-18", 4, GetRandomProbation(), 0, GetPicture(27));
            CreateEmployee("Gabriel", "Jones", "1987-12-29", "gabrielj@dx-email.com", "Retail Coordinator", 1, "(310) 555-8372", 34.0865439, -118.4173867, "1008 Elden Way", "Beverly Hills", "90210", 1, "2005-08-14", 2, GetRandomProbation(), 0, GetPicture(1));
            CreateEmployee("Lucy", "Ball", "1986-08-09", "lucyb@dx-email.com", "Sales Assistant", 2, "(310) 555-2426", 34.0298544, -118.5193586, "203 Chautauqua Blvd", "Pacific Palisades", "90272", 1, "2006-07-19", 1, GetRandomProbation(), 0, GetPicture(39));
            CreateEmployee("James", "Packard", "1985-06-22", "jamesp@dx-email.com", "Retail Sales Manager", 1, "(661) 555-7577", 35.3943365, -119.0188144, "3801 Chester Ave", "Bakersfield", "93301", 1, "2010-11-11", 1, GetRandomProbation(), 1, GetPicture(28));
            CreateEmployee("Hannah", "Brooklyn", "1984-07-02", "hannahb@dx-email.com", "Online Sales Manager", 4, "(805) 555-7247", 35.2769908, -120.6662562, "536 Marsh Street", "San Luis Obispo", "93401", 1, "2011-01-08", 1, GetRandomProbation(), 1, GetPicture(35));
            CreateEmployee("Harvey", "Mudd", "1989-05-11", "harveym@dx-email.com", "Retail Sales Manager", 1, "(831) 555-5379", 36.6008956, -121.8955484, "351 Pacific St", "Monterey", "93940", 1, "2012-03-18", 1, GetRandomProbation(), 1, GetPicture(2));
            CreateEmployee("Clark", "Morgan", "1988-04-07", "clarkm@dx-email.com", "Retail Sales Manager", 1, "(925) 555-3752", 37.991366, -122.13203, "4202 Alhambra Ave", "Martinez", "94553", 1, "2012-04-11", 1, GetRandomProbation(), 1, GetPicture(3));
            CreateEmployee("Todd", "Hoffman", "1987-03-25", "toddh@dx-email.com", "Retail Sales Manager", 1, "(925) 555-4728", 37.651776, -121.769828, "2647 Arroyo Rd", "Livermore", "94550", 1, "2012-04-19", 1, GetRandomProbation(), 1, GetPicture(7));
            CreateEmployee("Jack", "Garmin", "1988-09-11", "jackg@dx-email.com", "Support Assistant", 1, "(213) 555-2828", 33.7069575, -118.2934607, "807 West Paseo Del Mar", "Los Angeles", "90731", 1, "2009-03-17", 2, GetRandomProbation(), 0, GetPicture(14));
            CreateEmployee("Lincoln", "Bartlett", "1990-08-02", "lincolnb@dx-email.com", "Sales Assistant", 1, "(213) 555-2587", 34.0559117, -118.2365998, "800 N Alameda St", "Los Angeles", "90012", 1, "2012-05-11", 1, GetRandomProbation(), 0, GetPicture(23));
            CreateEmployee("Brad", "Farkus", "1991-03-17", "bradf@dx-email.com", "Engineer", 1, "(213) 555-2747", 34.1005052, -118.3702913, "1635 Woods Drive", "Los Angeles", "90069", 1, "2010-04-15", 4, GetRandomProbation(), 3, GetPicture(9));
            CreateEmployee("Jennifer", "Hobbs", "1992-07-14", "jennyh@dx-email.com", "Shipping Assistant", 2, "(310) 555-0850", 34.0300792, -118.5188194, "205 Chautauqua Boulevard", "Los Angeles", "90069", 1, "2011-12-11", 3, GetRandomProbation(), 3, GetPicture(46));
            CreateEmployee("Dallas", "Lou", "1994-08-19", "dallas@dx-email.com", "Shipping Assistant", 1, "(213) 555-0835", 34.0402554, -118.2514517, "1 Bunker Hill", "Los Angeles", "90013", 1, "2012-06-18", 3, GetRandomProbation(), 3, GetPicture(21));
            CreateEmployee("Stu", "Pizaro", "1985-09-11", "stu@dx-email.com", "Engineer", 1, "(213) 555-0988", 34.0534768, -118.2428934, "200 N. Spring St", "Los Angeles", "90012", 1, "2011-07-19", 4, GetRandomProbation(), 3, GetPicture(29));
            sqlExecutor.CommitChanges();
            employees = objectSpace.GetObjects<Employee>().OrderBy(e => e.FullName).ToList();
        }
        private void CreateCustomers() {
            string profile = Encoding.UTF8.GetString(GetResourceFileData("Resources.CustomerProfile.txt"));
            CreateCustomer("Super Mart of the West", "702 SW 8th Street", "Bentonville", "72716", 2, "P O Box 5342427", "Bentonville", "72716", 2, 36.3643253, -94.216604, "(800) 555-2797", "(800) 555-2171", "http://www.nowebsitesupermart.com", profile, 475000000000, 25, 11000, 0);
            CreateCustomer("Electronics Depot", "2455 Paces Ferry Road NW", "Atlanta", "30339", 11, "P O Box 6593265", "Atlanta", "30339", 11, 33.8788145, -84.4645184, "(800) 595-3232", "(800) 595-3231", "http://www.nowebsitedepot.com", profile, 30000000000, 20, 5000, 0);
            CreateCustomer("K&S Music", "1000 Nicllet Mall", "Minneapolis", "55403", 24, "P O Box 8596565", "Minneapolis", "55403", 24, 44.9691279, -93.2878982, "(612) 304-6073", "(612) 304-6074", "http://www.nowebsitemusic.com", profile, 35000000000, 28, 19000, 0);
            CreateCustomer("Tom's Club", "999 Lake Drive", "Issaquah", "98027", 47, "P O Box 3433125", "Issaquah", "98124", 47, 47.558548, -122.015436, "(800) 955-2292", "(800) 955-2293", "http://www.nowebsitetomsclub.com", profile, 40000000000, 33, 3000, 0);
            CreateCustomer("E-Mart", "3333 Beverly Rd", "Hoffman Estates", "60179", 14, "P O Box 2424569", "Hoffman Estates", "60179", 14, 42.0817248, -88.2193381, "(847) 286-2500", "(847) 286-2501", "http://www.nowebsiteemart.com", profile, 20000000000, 31, 4000, 0);
            CreateCustomer("Walters", "200 Wilmot Rd", "Deerfield", "60015", 14, "P O Box 3885696", "Deerfield", "60015", 14, 42.1711365, -87.8445119, "(847) 940-2500", "(847) 940-2501", "http://www.nowebsitewalters.com", profile, 10000000000, 28, 19000, 0);
            CreateCustomer("StereoShack", "400 Commerce S", "Fort Worth", "76102", 43, "P O Box 7814522", "Fort Worth", "76102", 43, 32.7579468, -97.3246534, "(817) 820-0741", "(817) 820-0742", "http://www.nowebsiteshack.com", profile, 45000000000, 33, 11000, 0);
            CreateCustomer("Circuit Town", "2200 Kensington Court", "Oak Brook", "60523", 14, "P O Box 3996325", "Oak Brook", "60523", 14, 41.8397865, -87.9535534, "(800) 955-2929", "(800) 955-9392", "http://www.nowebsitecircuittown.com", profile, 35000000000, 24, 5000, 0);
            CreateCustomer("Premier Buy", "7601 Penn Avenue South", "Richfield", "55423", 24, "P O Box 4141288", "Richfield", "55423", 24, 44.8735964, -93.2835137, "(612) 291-1000", "(612) 291-2001", "http://www.nowebsitepremierbuy.com", profile, 45000000000, 24, 16000, 0);
            CreateCustomer("ElectrixMax", "263 Shuman Blvd", "Naperville", "60563", 14, "P O Box 6386854", "Naperville", "60563", 14, 41.7962928, -88.1974148, "(630) 438-7800", "(630) 438-7801", "http://www.nowebsiteelectrixmax.com", profile, 30000000000, 23, 12000, 0);
            CreateCustomer("Video Emporium", "1201 Elm Street", "Dallas", "75270", 43, "P O Box 8578756", "Dallas", "75270", 43, 32.7814576, -96.8019445, "(214) 854-3000", "(214) 854-3001", "http://www.nowebsitevideoemporium.com", profile, 10000000000, 25, 10000, 0);
            CreateCustomer("Screen Shop", "1000 Lowes Blvd", "Mooresville", "28117", 34, "P O Box 5622247", "Mooresville", "28117", 34, 35.5848596, -80.8100724, "(800) 445-6937", "(800) 445-6938", "http://www.nowebsitescreenshop.com", profile, 40000000000, 24, 12000, 0);
            CreateCustomer("Braeburn", "1 Infinite Loop", "Cupertino", "95014", 1, "P O Box 7487436", "Cupertino", "95014", 1, 37.314784, -122.045664, "(408) 996-1010", "(408) 996-1012", "http://www.nowebsitebraeburn.com", profile, 30000000000, 31, 15000, 0);
            CreateCustomer("PriceCo", "30 Hunter Lane", "Camp Hill", "17011", 38, "P O Box 8452277", "Camp Hill", "17011", 38, 40.2398118, -76.9199742, "(717) 761-2633", "(717) 761-2334", "http://www.nowebsitepriceco.com", profile, 305000000000, 23, 15000, 0);
            CreateCustomer("Ultimate Gadget", "1557 Watson Blvd", "Warner Robbins", "31093", 11, "P O Box 2653499", "Warner Robbins", "31093", 11, 32.6601786, -83.666758, "(995) 623-6785", "(995) 623-6786", "http://www.nowebsiteultimategadget.com", profile, 155000000000, 29, 9000, 0);
            CreateCustomer("EZ Stop", "618 Michillinda Ave.", "Arcadia", "91007", 1, "P O Box 5623325", "Arcadia", "91007", 1, 34.1216975, -118.0478826, "(626) 265-8632", "(626) 265-8633", "http://www.nowebsiteezstop.com", profile, 90000000000, 34, 18000, 0);
            CreateCustomer("Clicker", "1100 W. Artesia Blvd.", "Compton", "90220", 1, "P O Box 8547888", "Compton", "90220", 1, 33.871597, -118.242668, "(310) 884-9000", "(310) 884-9001", "http://www.nowebsiteclicker.com", profile, 120000000000, 28, 3000, 0);
            CreateCustomer("Store of America", "2401 Utah Ave. South", "Seattle", "98134", 47, "P O Box 7887265", "Seattle", "98134", 47, 47.583863, -122.3406748, "(206) 447-1575", "(206) 447-1576", "http://www.nowebsiteamerica.com", profile, 200000000000, 22, 16000, 0);
            CreateCustomer("Zone Toys", "1945 S Cienega Boulevard", "Los Angeles", "90034", 1, "P O Box 7215423", "Los Angeles", "90034", 1, 34.0337251, -118.3769743, "(310) 237-5642", "(310) 237-5643", "http://www.nowebsitezonetoys.com", profile, 75000000000, 27, 9000, 0);
            CreateCustomer("ACME", "2525 E El Segundo Blvd", "El Segundo", "90245", 1, "P O Box 2412433", "El Segundo", "90245", 1, 33.9170969, -118.4173459, "(310) 536-0611", "(310) 536-0612", "http://www.nowebsiteacme.com", profile, 65000000000, 24, 8000, 0);
            sqlExecutor.AddCustomSql("UPDATE [Customers] SET [TotalStores] = (SELECT COUNT(*) FROM [CustomerStores] WHERE [CustomerID] = [Customers].[ID] AND [GCRecord] = 0)");
            sqlExecutor.AddCustomSql("UPDATE [Customers] SET [TotalEmployees] = (SELECT COUNT(*) FROM [CustomerEmployees] WHERE [CustomerID] = [Customers].[ID] AND [GCRecord] = 0)");
            sqlExecutor.CommitChanges();
            customers = objectSpace.GetObjects<Customer>();
        }
        private void CreateCustomerStores() {
            // GetNextCustomer - returns the next customer in the list, cycling through the list as needed.
            int customerIndex = 0;
            var GetNextCustomer = () => {
                var customer = customers[customerIndex];
                customerIndex++;
                if(customerIndex >= customers.Count) {
                    customerIndex = 0;
                }
                return customer;
            };
            // GetNextEmblem - returns the next emblem in the list, cycling through the list as needed.
            int emblemIndex = 0;
            var GetNextEmblem = () => {
                var emblem = emblems[emblemIndex];
                emblemIndex++;
                if(emblemIndex >= emblems.Count) {
                    emblemIndex = 0;
                }
                return emblem;
            };
            var customer = GetNextCustomer();
            CreateCustomerStore("634 S Spring St, Los Angeles, CA 90014", "Los Angeles", 1, "90014", 34.0449023, -118.251336, customer, "(213) 555-3724", "(213) 555-7539", 325, 55000, 320000000, GetNextEmblem(), "5231");
            CreateCustomerStore("1120 S Anaheim Blvd, Anaheim, CA 92805", "Anaheim", 1, "92805", 33.819348, -117.907791, customer, "(714) 555-0927", "(714) 555-4270", 311, 45000, 210000000, GetNextEmblem(), "5640");
            CreateCustomerStore("2121 Imperial Ave, San Diego, CA 92102", "San Diego", 1, "92102", 32.7060219, -117.1446513, customer, "(619) 555-2742", "(619) 555-0909", 421, 65000, 445000000, GetNextEmblem(), "5582");
            CreateCustomerStore("777 Story Rd, San Jose, CA 95122", "San Jose", 1, "95122", 37.3309801, -121.8601859, customer, "(415) 555-5678", "(415) 555-5202", 299, 40000, 111000000, GetNextEmblem(), "5430");
            CreateCustomerStore("1400 S Lamb Blvd, Las Vegas, NV 89104", "Las Vegas", 29, "89104", 36.1562599, -115.0797234, customer, "(702) 555-7299", "(702) 555-2794", 449, 70000, 375000000, GetNextEmblem(), "3355");
            CreateCustomerStore("2425 E 2Nd St, Reno, NV 89502", "Reno", 29, "89502", 39.5288362, -119.7820014, customer, "(775) 555-0729", "(775) 555-0729", 325, 50000, 274000000, GetNextEmblem(), "3453");
            CreateCustomerStore("2770 W Evans Ave, Denver, CO 80219", "Denver", 6, "80219", 39.6774459, -105.0216508, customer, "(303) 555-7209", "(303) 555-5792", 350, 49000, 295000000, GetNextEmblem(), "5676");
            CreateCustomerStore("4255 Cy Ave, Casper, WY 82604", "Casper", 50, "82604", 42.8169575, -106.374337, customer, "(307) 555-2790", "(307) 555-0009", 300, 50000, 200000000, GetNextEmblem(), "5488");
            CreateCustomerStore("350 Hope Ave, Salt Lake City, UT 84115", "Salt Lake City", 44, "84115", 40.739266, -111.9016279, customer, "(801) 555-7297", "(801) 555-5387", 275, 44000, 225000000, GetNextEmblem(), "3589");
            CreateCustomerStore("1607 W Bethany Home Rd, Phoenix, AZ 85015", "Phoenix", 5, "85015", 33.522307, -112.092979, customer, "(623) 555-0942", "(623) 555-4444", 350, 55000, 325000000, GetNextEmblem(), "2113");
            customer = GetNextCustomer();
            CreateCustomerStore("2701 Utah Ave South, Seattle, WA 98134", "Seattle", 47, "98134", 47.5787, -122.335918, customer, "(206) 467-9200", "(206) 467-9201", 0, 0, 0, GetNextEmblem(), "6369");
            CreateCustomerStore("9116 N Newport Hwy, Spokane, WA 99218", "Spokane", 47, "99218", 47.7410863, -117.407406, customer, "(253) 565-0334", "(253) 565-0333", 0, 0, 0, GetNextEmblem(), "6786");
            CreateCustomerStore("10120 SE Washington St, Portland, OR 97216", "Portland", 37, "97216", 45.516801, -122.5605466, customer, "(503) 261-8543", "(503) 261-8544", 0, 0, 0, GetNextEmblem(), "6233");
            CreateCustomerStore("1045 Green Acres Rd, Eugene, OR 97408", "Eugene", 37, "97408", 44.0933122, -123.0940089, customer, "(541) 672-1823", "(541) 672-1824", 0, 0, 0, GetNextEmblem(), "4029");
            CreateCustomerStore("5859 Antelope Rd, Sacramento, CA 95842", "Sacramento", 1, "95842", 38.7044432, -121.3281187, customer, "(209) 263-6017", "(209) 263-6018", 0, 0, 0, GetNextEmblem(), "6669");
            CreateCustomerStore("3555 Sports Arena Blvd, San Diego, CA 92110", "San Diego", 1, "92110", 32.752608, -117.2136205, customer, "(707) 251-0162", "(707) 251-0163", 0, 0, 0, GetNextEmblem(), "6634");
            CreateCustomerStore("800 N Brookhurst St, Anaheim, CA 92801", "Anaheim", 1, "92801", 33.8417642, -117.9574243, customer, "(209) 474-8285", "(209) 474-8286", 0, 0, 0, GetNextEmblem(), "6647");
            CreateCustomerStore("1401 S Lamb Blvd, Las Vegas, NV 89104", "Las Vegas", 29, "89104", 36.156542, -115.082355, customer, "(775) 886-4455", "(775) 886-4455", 0, 0, 0, GetNextEmblem(), "3303");
            CreateCustomerStore("1001 Steamboat Pkwy, Reno, NV 89521", "Reno", 29, "89521", 39.4248401, -119.741152, customer, "(775) 851-6000", "(775) 851-6001", 0, 0, 0, GetNextEmblem(), "3671");
            CreateCustomerStore("3639 E Federal Way, Boise, ID 83705", "Boise", 13, "83705", 43.567868, -116.184696, customer, "(208) 939-7648", "(208) 939-7649", 0, 0, 0, GetNextEmblem(), "1806");
            customer = GetNextCustomer();
            CreateCustomerStore("450 N Capital Ave, San Jose, CA 95133", "San Jose", 1, "95133", 37.3743111, -121.8449032, customer, "(408) 254-8931", "(408) 254-8931", 21, 0, 0, GetNextEmblem(), "4711");
            CreateCustomerStore("5600 Whittier Blvd, Los Angeles, CA 90022", "Los Angeles", 1, "90022", 34.0167724, -118.1507043, customer, "(559) 431-8622", "(559) 431-8622", 26, 0, 0, GetNextEmblem(), "4106");
            CreateCustomerStore("4734 E Ray Rd, Phoenix, AZ 85044", "Phoenix", 5, "85044", 33.3215784, -111.9812258, customer, "(928) 771-8400", "(928) 771-8401", 24, 0, 0, GetNextEmblem(), "6225");
            CreateCustomerStore("5255 E Broadway Blvd, Tucson, AZ 85711", "Tucson", 5, "85711", 32.2231726, -110.8806545, customer, "(520) 745-8001", "(520) 745-8002", 18, 0, 0, GetNextEmblem(), "3385");
            CreateCustomerStore("4100 Blue Diamond Rd, Las Vegas, NV 89139", "Las Vegas", 29, "89139", 36.0405315, -115.1956325, customer, "(702) 451-5959", "(702) 451-5958", 22, 0, 0, GetNextEmblem(), "4541");
            CreateCustomerStore("6845 Sierra Center Pkwy, Reno, NV 89511", "Reno", 29, "89511", 39.4641671, -119.7778561, customer, "(775) 853-8900", "(775) 853-8901", 19, 0, 0, GetNextEmblem(), "4238");
            CreateCustomerStore("7025 Park Centre Dr, Salt Lake City, UT 84121", "Salt Lake City", 44, "84121", 40.6247333, -111.8511677, customer, "(435) 627-2030", "(435) 627-2030", 21, 0, 0, GetNextEmblem(), "3053");
            CreateCustomerStore("7930 Northfield Blvd, Denver, CO 80238", "Denver", 6, "80238", 39.7836121, -104.8952987, customer, "(801) 255-3301", "(801) 255-3302", 24, 0, 0, GetNextEmblem(), "3527");
            CreateCustomerStore("633 N Milwaukee St, Boise, ID 83704", "Boise", 13, "83704", 43.610327, -116.286214, customer, "(801) 224-6007", "(801) 224-6008", 18, 0, 0, GetNextEmblem(), "9139");
            CreateCustomerStore("1401 2nd Ave, Seattle, WA 98101", "Seattle", 47, "98101", 47.6083634, -122.3384885, customer, "(360) 943-9955", "(360) 943-9956", 23, 0, 0, GetNextEmblem(), "2007");
            customer = GetNextCustomer();
            CreateCustomerStore("7981 East Stockton Boulevard, Sacramento, CA 95823", "Sacramento", 1, "95823", 38.468475, -121.414341, customer, "(650) 872-2021", "(650) 872-2021", 261, 0, 0, GetNextEmblem(), "9606");
            CreateCustomerStore("2345 Fenton Pkwy, San Diego, CA 92108", "San Diego", 1, "92108", 32.7822946, -117.1286355, customer, "(619) 205-1501", "(619) 205-1502", 333, 0, 0, GetNextEmblem(), "4223");
            CreateCustomerStore("4849 NE 138th Ave, Portland, OR 97230", "Portland", 37, "97230", 45.5588786, -122.5212699, customer, "(503) 371-1729", "(503) 371-1728", 309, 0, 0, GetNextEmblem(), "3401");
            CreateCustomerStore("1818 South 300 West, Salt Lake City, UT 84115", "Salt Lake City", 44, "84115", 40.7314743, -111.9009834, customer, "(801) 317-3950", "(801) 317-3950", 278, 0, 0, GetNextEmblem(), "3831");
            CreateCustomerStore("2828 Chad Drive, Eugene, OR 97408", "Eugene", 37, "97408", 44.0888556, -123.0662122, customer, "(406) 543-6445", "(406) 543-6445", 275, 0, 0, GetNextEmblem(), "2956");
            CreateCustomerStore("6720 NE 84th Street, Vancouver, WA 98665", "Vancouver", 47, "98665", 45.6854543, -122.6039065, customer, "(360) 828-2262", "(306) 828-2263", 323, 0, 0, GetNextEmblem(), "1803");
            CreateCustomerStore("5050 N Nevada Ave, Colorado Springs, CO 80918", "Colorado Springs", 6, "80918", 38.9052523, -104.821879, customer, "(303) 463-3603", "(303) 463-3604", 284, 0, 0, GetNextEmblem(), "8602");
            CreateCustomerStore("500 Eubank Blvd SE, Albuquerque, NM 87123", "Albuquerque", 32, "87123", 35.068225, -106.530385, customer, "(505) 332-6603", "(505) 332-6604", 269, 0, 0, GetNextEmblem(), "7337");
            CreateCustomerStore("4570 E Cactus Rd, Phoenix, AZ 85032", "Phoenix", 5, "85032", 33.6036067, -111.9859722, customer, "(928) 541-2203", "(928) 541-2204", 250, 0, 0, GetNextEmblem(), "4196");
            CreateCustomerStore("2901 Los Feliz Boulevard, Los Angeles, CA 90039", "Los Angeles", 1, "90039", 34.1285322, -118.2636821, customer, "(541) 383-2299", "(541) 383-2299", 303, 0, 0, GetNextEmblem(), "1502");
            customer = GetNextCustomer();
            CreateCustomerStore("9955 Coors Bypass NW, Albuquerque, NM 87114", "Albuquerque", 32, "87114", 35.19547, -106.66139, customer, "(818) 843-4026", "(818) 843-4027", 0, 0, 0, GetNextEmblem(), "5963");
            CreateCustomerStore("363 S Broadway, Denver, CO 80209", "Denver", 6, "80209", 39.7100089, -104.9875949, customer, "(650) 571-6177", "(650) 571-6178", 0, 0, 0, GetNextEmblem(), "7303");
            CreateCustomerStore("5405 University Ave, San Diego, CA 92105", "San Diego", 1, "92105", 32.7470346, -117.0777832, customer, "(760) 788-7886", "(760) 788-7887", 0, 0, 0, GetNextEmblem(), "4290");
            CreateCustomerStore("2222 E Lincoln Ave, Anaheim, CA 92806", "Anaheim", 1, "92806", 33.8386396, -117.8860901, customer, "(909) 861-7741", "(909) 861-7742", 0, 0, 0, GetNextEmblem(), "2222");
            CreateCustomerStore("5100 Stockton Blvd, Sacramento, CA 95820", "Sacramento", 1, "95820", 38.5282675, -121.4455995, customer, "(209) 826-8866", "(209) 826-8867", 0, 0, 0, GetNextEmblem(), "4117");
            CreateCustomerStore("3020 N Nevada ST, Colorado Springs, CO 80907", "Colorado Springs", 6, "80907", 38.8743973, -104.8196981, customer, "(541) 757-8840", "(541) 757-8841", 0, 0, 0, GetNextEmblem(), "4332");
            CreateCustomerStore("1770 W 4100 S, Salt Lake City, UT 84119", "Salt Lake City", 44, "84119", 40.683217, -111.940679, customer, "(541) 673-5113", "(541) 673-5112", 0, 0, 0, GetNextEmblem(), "4162");
            CreateCustomerStore("7055 East Broadway, Tucson, AZ 85710", "Tucson", 5, "85710", 32.2224233, -110.84244, customer, "(707) 444-9605", "(707) 444-9606", 0, 0, 0, GetNextEmblem(), "4996");
            CreateCustomerStore("2526 W Northern Ave, Phoenix, AZ 97045", "Phoenix", 5, "97045", 33.5542171, -112.1142526, customer, "(503) 655-7050", "(503) 655-7051", 0, 0, 0, GetNextEmblem(), "3228");
            CreateCustomerStore("12350 Ne Sandy Blvd, Portland, OR 97230", "Portland", 37, "97230", 45.5558528, -122.5353375, customer, "(503) 255-8903", "(503) 255-8904", 0, 0, 0, GetNextEmblem(), "8668");
            customer = GetNextCustomer();
            CreateCustomerStore("1720 W La Palma Ave, Anaheim, CA 83709", "Anaheim", 1, "83709", 33.8465056, -117.9428743, customer, "(208) 319-0191", "(208) 318-0192", 51, 0, 0, GetNextEmblem(), "7569");
            CreateCustomerStore("3501 Lomas Blvd NE, Albuquerque, NM 87106", "Albuquerque", 32, "87106", 35.087881, -106.604853, customer, "(208) 319-1271", "(208) 319-1272", 49, 0, 0, GetNextEmblem(), "1203");
            CreateCustomerStore("625 N 19TH St, Colorado Springs, CO 80904", "Colorado Springs", 6, "80904", 38.8485835, -104.8494101, customer, "(970) 208-1014", "(970) 208-1015", 57, 0, 0, GetNextEmblem(), "5592");
            CreateCustomerStore("1671 E Main St, Boise, ID 83706", "Boise", 13, "83706", 43.6202243, -116.2126104, customer, "(970) 564-9156", "(970) 564-9157", 51, 0, 0, GetNextEmblem(), "4776");
            CreateCustomerStore("1071 Cy Ave, Casper, WY 82604", "Casper", 50, "82604", 42.833982, -106.33761, customer, "(307) 382-2536", "(307) 382-2537", 61, 0, 0, GetNextEmblem(), "6128");
            CreateCustomerStore("3555 Coloradi Blvd, Denver, CO 80207", "Denver", 6, "80207", 39.77242, -104.940473, customer, "(303) 320-7847", "(303) 320-7848", 48, 0, 0, GetNextEmblem(), "6356");
            CreateCustomerStore("400 E. 5Th Ave, Spokane, WA 99202", "Spokane", 47, "99202", 47.6507492, -117.405241, customer, "(720) 283-6236", "(720) 283-6236", 58, 0, 0, GetNextEmblem(), "7976");
            CreateCustomerStore("6330 35th Ave SW, Seattle, WA 98144", "Seattle", 47, "98144", 47.5455034, -122.3760251, customer, "(206) 329-6850", "(206) 329-6851", 63, 0, 0, GetNextEmblem(), "6393");
            CreateCustomerStore("6708 NE 63RD ST, Vancouver, WA 98661", "Vancouver", 47, "98661", 45.6683568, -122.603626, customer, "(360) 455-0029", "(360) 455-0028", 65, 0, 0, GetNextEmblem(), "8333");
            CreateCustomerStore("3910 E 22nd St, Tucson, AZ 85711", "Tucson", 5, "85711", 32.2066365, -110.9090317, customer, "(425) 334-1523", "(425) 334-1524", 66, 0, 0, GetNextEmblem(), "4700");
            customer = GetNextCustomer();
            CreateCustomerStore("3312 University, San Diego, CA 92104", "San Diego", 1, "92104", 32.7493836, -117.120995, customer, "(310) 287-4425", "(310) 287-4426", 26, 2750, 685000, GetNextEmblem(), "3115");
            CreateCustomerStore("4494 N Rancho Dr, Las Vegas, NV 89130", "Las Vegas", 29, "89130", 36.2411889, -115.2338166, customer, "(702) 433-5021", "(702) 433-5022", 23, 2500, 660000, GetNextEmblem(), "3197");
            CreateCustomerStore("4015 N 16th St, Phoenix, AZ 85016", "Phoenix", 5, "85016", 33.4939047, -112.0464948, customer, "(602) 265-3344", "(602) 265-3345", 24, 2700, 650000, GetNextEmblem(), "9956");
            CreateCustomerStore("5211 Ouray Rd NW, Albuquerque, NM 87120", "Albuquerque", 32, "87120", 35.112949, -106.7004878, customer, "(505) 831-5946", "(505) 831-5947", 19, 2400, 625000, GetNextEmblem(), "4857");
            CreateCustomerStore("750 W 7th St, Los Angeles, CA 90017", "Los Angeles", 1, "90017", 34.0480786, -118.2582987, customer, "(208) 467-6901", "(208) 467-6902", 21, 2400, 615000, GetNextEmblem(), "3042");
            CreateCustomerStore("680 S State St, Salt Lake City, UT 84111", "Salt Lake City", 44, "84111", 40.754436, -111.888665, customer, "(801) 825-7638", "(801) 825-7639", 23, 2650, 630000, GetNextEmblem(), "8621");
            CreateCustomerStore("919 S W 5th Ave, Portland, OR 97204", "Portland", 37, "97204", 45.5171676, -122.6787486, customer, "(503) 643-1650", "(503) 643-1651", 21, 2450, 632000, GetNextEmblem(), "3732");
            CreateCustomerStore("4750 N Division, Spokane, WA 99207", "Spokane", 47, "99207", 47.702709, -117.4091482, customer, "(509) 487-8991", "(509) 487-8992", 19, 2350, 605000, GetNextEmblem(), "2366");
            CreateCustomerStore("626 16th St, Denver, CO 80202", "Denver", 6, "80202", 39.7448441, -104.991985, customer, "(970) 224-4437", "(970) 224-4438", 27, 2800, 700000, GetNextEmblem(), "3125");
            CreateCustomerStore("675 6th Ave, San Diego, CA 92101", "San Diego", 1, "92101", 32.7122276, -117.1591048, customer, "(619) 435-8032", "(619) 435-8033", 0, 0, 0, GetNextEmblem(), "7466");
            customer = GetNextCustomer();
            CreateCustomerStore("513 S Western Ave, Los Angeles, CA 90020", "Los Angeles", 1, "90020", 34.0648696, -118.3093951, customer, "(760) 440-3380", "(760) 440-3381", 0, 0, 0, GetNextEmblem(), "7565");
            CreateCustomerStore("2253 Lincoln Ave, San Jose, CA 95125", "San Jose", 1, "95125", 37.2894243, -121.8878619, customer, "(760) 602-0400", "(760) 602-0401", 0, 0, 0, GetNextEmblem(), "7112");
            CreateCustomerStore("2125 Del Paso Blvd, Sacramento, CA 95815", "Sacramento", 1, "95815", 38.610404, -121.451038, customer, "(805) 671-5024", "(805) 671-5025", 0, 0, 0, GetNextEmblem(), "8911");
            CreateCustomerStore("4705 W State St, Boise, ID 83703", "Boise", 13, "83703", 43.6477888, -116.2474826, customer, "(818) 784-6274", "(818) 784-6273", 0, 0, 0, GetNextEmblem(), "8752");
            CreateCustomerStore("612 E 400 S, Salt Lake City, UT 84102", "Salt Lake City", 44, "84102", 40.7605516, -111.8734661, customer, "(714) 892-4463", "(714) 892-4464", 0, 0, 0, GetNextEmblem(), "8265");
            CreateCustomerStore("2424 N Division St, Spokane, WA 99207", "Spokane", 47, "99207", 47.6800644, -117.4104162, customer, "(530) 273-6608", "(530) 273-6609", 0, 0, 0, GetNextEmblem(), "7521");
            CreateCustomerStore("2100 E 2nd St, Casper, WY 82609", "Casper", 50, "82609", 42.8489638, -106.2973046, customer, "(209) 772-1337", "(209) 772-1338", 0, 0, 0, GetNextEmblem(), "7799");
            CreateCustomerStore("261 W 2100, Salt Lake City, UT 84115", "Salt Lake City", 44, "84115", 40.7242031, -111.8981749, customer, "(801) 826-5686", "(801) 826-5687", 50, 25000, 12000000, GetNextEmblem(), "1512");
            CreateCustomerStore("9477 SW Washington Square Rd, Portland, OR 97223", "Portland", 37, "97223", 45.4471365, -122.7822613, customer, "(801) 625-0209", "(801) 625-0208", 62, 31000, 13000000, GetNextEmblem(), "2238");
            CreateCustomerStore("534 NE Northgate Way, Seattle, WA 98125", "Seattle", 47, "98125", 47.7089458, -122.321794, customer, "(602) 454-9566", "(602) 454-9567", 51, 28000, 12125000, GetNextEmblem(), "2385");
            customer = GetNextCustomer();
            CreateCustomerStore("5311 S Calle Santa Cruz, Tucson, AZ 85706", "Tucson", 5, "85706", 32.1551131, -110.9903352, customer, "(602) 306-2741", "(602) 306-2742", 47, 26000, 12750000, GetNextEmblem(), "3263");
            CreateCustomerStore("2050 N Rainbow Blvd, Las Vegas, NV 89108", "Las Vegas", 29, "89108", 36.1963965, -115.2387154, customer, "(702) 538-8566", "(702) 538-5867", 61, 28000, 13000000, GetNextEmblem(), "3557");
            CreateCustomerStore("5575 S Virginia St, Reno, NV 89502", "Reno", 29, "89502", 39.4746323, -119.7881545, customer, "(775) 448-9797", "(775) 448-9796", 69, 32000, 13500000, GetNextEmblem(), "2030");
            CreateCustomerStore("55 Hotel Cir NE, Albuquerque, NM 87123", "Albuquerque", 32, "87123", 35.0821491, -106.52751, customer, "(208) 467-9093", "(208) 467-9094", 44, 25000, 12000000, GetNextEmblem(), "3321");
            CreateCustomerStore("8363 W Franklin Rd, Boise, ID 83709", "Boise", 13, "83709", 43.6048977, -116.285658, customer, "(208) 855-1424", "(208) 855-1425", 51, 27000, 12125000, GetNextEmblem(), "3799");
            CreateCustomerStore("3150 New Center Point, Colorado Springs, CO 80922", "Colorado Springs", 6, "80922", 38.878076, -104.718513, customer, "(970) 748-5523", "(970) 748-5524", 53, 27000, 12250000, GetNextEmblem(), "1996");
            CreateCustomerStore("1949 E Camelback Rd, Phoenix, AZ 85016", "Phoenix", 5, "85016", 33.507557, -112.040116, customer, "(970) 577-2625", "(970) 587-3626", 49, 27000, 12500000, GetNextEmblem(), "3532");
            CreateCustomerStore("8985 Venice Boulevard, Los Angeles, CA 90034", "Los Angeles", 1, "90034", 34.0270492, -118.3928161, customer, "(720) 963-0375", "(720) 963-0378", 0, 0, 0, GetNextEmblem(), "4228");
            CreateCustomerStore("930 North West 14th Avenue, Portland, OR 97209", "Portland", 37, "97209", 45.529815, -122.684863, customer, "(503) 220-0148", "(503) 220-0149", 0, 0, 0, GetNextEmblem(), "4719");
            CreateCustomerStore("7601 B North East Vancouver Plaza, Vancouver, WA 98662", "Vancouver", 47, "98662", 45.6488071, -122.5955953, customer, "(360) 254-1916", "(360) 254-1917", 0, 0, 0, GetNextEmblem(), "5628");
            customer = GetNextCustomer();
            CreateCustomerStore("2171 Monterey Highway, San Jose, CA 95125", "San Jose", 1, "95125", 37.3040066, -121.8662925, customer, "(206) 789-8839", "(206) 789-8835", 0, 0, 0, GetNextEmblem(), "4801");
            CreateCustomerStore("2509 South Broadway, Boise, ID 83706", "Boise", 13, "83706", 43.580331, -116.19433, customer, "(208) 422-0360", "(208) 422-0365", 0, 0, 0, GetNextEmblem(), "5330");
            CreateCustomerStore("6013 South Virginia Street, Reno, NV 89502", "Reno", 29, "89502", 39.4711048, -119.7864276, customer, "(775) 853-6666", "(775) 853-6668", 0, 0, 0, GetNextEmblem(), "5262");
            CreateCustomerStore("40 Hotel Circle NE, Albuquerque, NM 87123", "Albuquerque", 32, "87123", 35.084944, -106.52941, customer, "(408) 978-1129", "(408) 978-1128", 0, 0, 0, GetNextEmblem(), "4112");
            CreateCustomerStore("1707 J Street, Sacramento, CA 95814", "Sacramento", 1, "95814", 38.5777994, -121.4836055, customer, "(650) 254-0102", "(650) 254-0103", 0, 0, 0, GetNextEmblem(), "4511");
            CreateCustomerStore("928 West Camelback Road, Phoenix, AZ 85013", "Phoenix", 5, "85013", 33.509891, -112.085824, customer, "(602) 265-9515", "(602) 265-9514", 0, 0, 0, GetNextEmblem(), "3296");
            CreateCustomerStore("2860 Willamette Street, Eugene, OR 97405", "Eugene", 37, "97405", 44.0270001, -123.0907298, customer, "(714) 505-3942", "(714) 505-3943", 0, 0, 0, GetNextEmblem(), "4932");
            CreateCustomerStore("921 South Brookhurst Street, Anaheim, CA 92804", "Anaheim", 1, "92804", 33.8190826, -117.9599722, customer, "(360) 754-8014", "(360) 754-8015", 77, 0, 0, GetNextEmblem(), "6009");
            CreateCustomerStore("5217 California Avenue SW, Seattle, WA 98136", "Seattle", 47, "98136", 47.5562064, -122.3869572, customer, "(206) 937-2191", "(206) 937-2192", 87, 0, 0, GetNextEmblem(), "6211");
            CreateCustomerStore("57 West 29th Avenue, Eugene, OR 97405", "Eugene", 37, "97405", 44.0266091, -123.0940138, customer, "(425) 454-6513", "(425) 454-6515", 78, 0, 0, GetNextEmblem(), "9632");
            customer = GetNextCustomer();
            CreateCustomerStore("2800 NE 162nd Avenue, Vancouver, WA 98682", "Vancouver", 47, "98682", 45.643385, -122.506871, customer, "(360) 253-5613", "(360) 253-5615", 76, 0, 0, GetNextEmblem(), "4521");
            CreateCustomerStore("2419 Del Paso Boulevard, Sacramento, CA 95815", "Sacramento", 1, "95815", 38.611968, -121.4491135, customer, "(916) 922-5433", "(916) 922-5434", 96, 0, 0, GetNextEmblem(), "8484");
            CreateCustomerStore("3055 McKee Road, San Jose, CA 95127", "San Jose", 1, "95127", 37.3750662, -121.8375866, customer, "(559) 441-0998", "(559) 441-0996", 102, 0, 0, GetNextEmblem(), "5991");
            CreateCustomerStore("750 16th Street, Denver, CO 80202", "Denver", 6, "80202", 39.7454353, -104.9929809, customer, "(661) 324-8974", "(661) 324-8975", 98, 0, 0, GetNextEmblem(), "5636");
            CreateCustomerStore("1100 Vista Avenue, Boise, ID 83705", "Boise", 13, "83705", 43.594525, -116.21302, customer, "(562) 435-2083", "(562) 435-2084", 88, 0, 0, GetNextEmblem(), "7951");
            CreateCustomerStore("836 Orange Avenue, San Diego, CA 92118", "San Diego", 1, "92118", 32.6882232, -117.1787769, customer, "(619) 435-6585", "(619) 435-6586", 84, 0, 0, GetNextEmblem(), "4959");
            CreateCustomerStore("220 South 7th East, Salt Lake City, UT 84101", "Salt Lake City", 44, "84101", 40.7843122, -111.8975035, customer, "(619) 563-0802", "(619) 563-0803", 95, 0, 0, GetNextEmblem(), "7125");
            CreateCustomerStore("810 East 29th Avenue, Spokane, WA 99201", "Spokane", 47, "99201", 47.6280714, -117.3988371, customer, "(480) 874-8120", "(480) 874-8121", 29, 0, 0, GetNextEmblem(), "8623");
            CreateCustomerStore("7751 N El Capitan Way, Las Vegas, NV 89143", "Las Vegas", 29, "89143", 36.302077, -115.2867259, customer, "(702) 561-2356", "(702) 561-2388", 36, 0, 0, GetNextEmblem(), "4469");
            CreateCustomerStore("1335 South 300 West, Salt Lake City, UT 84115", "Salt Lake City", 44, "84115", 40.740373, -111.898144, customer, "(801) 828-1640", "(801) 828-1641", 29, 0, 0, GetNextEmblem(), "5236");
            customer = GetNextCustomer();
            CreateCustomerStore("1800 West Valencia Road, Tucson, AZ 85746", "Tucson", 5, "85746", 32.1355782, -111.0046412, customer, "(520) 741-2400", "(520) 741-2401", 25, 0, 0, GetNextEmblem(), "1791");
            CreateCustomerStore("1620 North 75th Avenue, Phoenix, AZ 85035", "Phoenix", 5, "85035", 33.466782, -112.223003, customer, "(623) 845-6292", "(623) 845-6293", 33, 0, 0, GetNextEmblem(), "1042");
            CreateCustomerStore("4550 West Pico Boulevard, Los Angeles, CA 90019", "Los Angeles", 1, "90019", 34.0480276, -118.3354677, customer, "(323) 617-9570", "(323) 617-9571", 27, 0, 0, GetNextEmblem(), "2714");
            CreateCustomerStore("2318 Northside Drive, San Diego, CA 92108", "San Diego", 1, "92108", 32.781626, -117.125993, customer, "(619) 584-5500", "(619) 584-5501", 23, 0, 0, GetNextEmblem(), "1013");
            CreateCustomerStore("701 North Academy Boulevard, Colorado Springs, CO 80909", "Colorado Springs", 6, "80909", 38.8407521, -104.7553498, customer, "(719) 313-4650", "(719) 313-4651", 26, 0, 0, GetNextEmblem(), "2806");
            CreateCustomerStore("7990 West Overland Road, Boise, ID 83709", "Boise", 13, "83709", 43.5924921, -116.2821273, customer, "(208) 376-1001", "(208) 376-1002", 31, 0, 0, GetNextEmblem(), "7389");
            CreateCustomerStore("3010 Juan Tabo Boulevard N.E., Albuquerque, NM 87111", "Albuquerque", 32, "87111", 35.117841, -106.5143499, customer, "(505) 323-5816", "(505) 323-5817", 39, 0, 0, GetNextEmblem(), "1543");
            CreateCustomerStore("6671 Las Vegas Blvd, Las Vegas, NV 89119", "Las Vegas", 29, "89119", 36.0677531, -115.1761077, customer, "(702) 221-8826", "(702) 221-8825", 0, 0, 0, GetNextEmblem(), "7522");
            CreateCustomerStore("13925 S. Virginia Street, Reno, NV 89511", "Reno", 29, "89511", 39.4065597, -119.7511759, customer, "(775) 333-5460", "(775) 333-5461", 0, 0, 0, GetNextEmblem(), "7665");
            CreateCustomerStore("700 Southwest 5th Avenue, Portland, OR 97204", "Portland", 37, "97204", 45.517592, -122.6778558, customer, "(503) 265-2010", "(503) 265-2011", 0, 0, 0, GetNextEmblem(), "1645");
            customer = GetNextCustomer();
            CreateCustomerStore("2656 NE University Village Street, Seattle, WA 98105", "Seattle", 47, "98105", 47.6633563, -122.2985861, customer, "(206) 892-0433", "(206) 892-0432", 0, 0, 0, GetNextEmblem(), "2565");
            CreateCustomerStore("710 West Main Avenue, Spokane, WA 99201", "Spokane", 47, "99201", 47.6592469, -117.4225708, customer, "(509) 458-8080", "(509) 458-8081", 0, 0, 0, GetNextEmblem(), "2342");
            CreateCustomerStore("1685 Briargate Parkway, Colorado Springs, CO 80920", "Colorado Springs", 6, "80920", 38.9640953, -104.7952649, customer, "(719) 522-4460", "(719) 522-4461", 0, 0, 0, GetNextEmblem(), "1808");
            CreateCustomerStore("3000 E 1st Avenue, Denver, CO 80206", "Denver", 6, "80206", 39.7163733, -104.9543193, customer, "(303) 583-7310", "(303) 583-7311", 0, 0, 0, GetNextEmblem(), "1644");
            CreateCustomerStore("50 South Main Street, Salt Lake City, UT 84101", "Salt Lake City", 44, "84101", 40.7682768, -111.8914172, customer, "(801) 456-9400", "(801) 456-9401", 0, 0, 0, GetNextEmblem(), "1137");
            CreateCustomerStore("2905 East Skyline Drive, Tucson, AZ 85718", "Tucson", 5, "85718", 32.3230656, -110.9295816, customer, "(520) 209-7440", "(520) 209-7441", 0, 0, 0, GetNextEmblem(), "9456");
            CreateCustomerStore("2502 East Camelback Road, Phoenix, AZ 85016", "Phoenix", 5, "85016", 33.5104258, -112.0284918, customer, "(602) 606-1470", "(602) 606-1471", 0, 0, 0, GetNextEmblem(), "7902");
            CreateCustomerStore("2035 Hillhurst Ave, Los Angeles, CA 90027", "Los Angeles", 1, "90027", 34.1089628, -118.2879212, customer, "(323) 660-0687", "(323) 660-0688", 412, 0, 0, GetNextEmblem(), "6338");
            CreateCustomerStore("150 B Avenue, San Diego, CA 92118", "San Diego", 1, "92118", 32.6971504, -117.1707859, customer, "(619) 234-1523", "(619) 234-1523", 355, 0, 0, GetNextEmblem(), "8860");
            CreateCustomerStore("1520 North Cole Road, Boise, ID 83704", "Boise", 13, "83704", 43.6186341, -116.2742096, customer, "(208) 375-2542", "(208) 375-2543", 424, 0, 0, GetNextEmblem(), "3251");
            customer = GetNextCustomer();
            CreateCustomerStore("2801 A Eubank Blvd NE, Albuquerque, NM 87112", "Albuquerque", 32, "87112", 35.115187, -106.5349296, customer, "(505) 298-7571", "(505) 298-7572", 398, 0, 0, GetNextEmblem(), "3452");
            CreateCustomerStore("8410 Farm Road, Las Vegas, NV 89131", "Las Vegas", 29, "89131", 36.3000254, -115.2798639, customer, "(702) 658-2030", "(702) 658-2031", 449, 0, 0, GetNextEmblem(), "2757");
            CreateCustomerStore("3075 Hilyard Street, Eugene, OR 97405", "Eugene", 37, "97405", 44.0231039, -123.0809254, customer, "(541) 687-1742", "(541) 687-1743", 376, 0, 0, GetNextEmblem(), "2856");
            CreateCustomerStore("5415 Sw Beaverton Hwy, Portland, OR 97221", "Portland", 37, "97221", 45.4878679, -122.7319582, customer, "(503) 246-1713", "(503) 246-1714", 362, 0, 0, GetNextEmblem(), "3471");
            CreateCustomerStore("2625 East 2nd Street, Casper, WY 82609", "Casper", 50, "82609", 42.8480913, -106.2922869, customer, "(307) 237-9361", "(307) 237-9362", 333, 0, 0, GetNextEmblem(), "4171");
            CreateCustomerStore("8750 N Union Blvd, Colorado Springs, CO 80920", "Colorado Springs", 6, "80920", 38.9586847, -104.7667521, customer, "(719) 282-9066", "(719) 282-9067", 311, 0, 0, GetNextEmblem(), "2639");
            CreateCustomerStore("323 S. Broadway, Denver, CO 80209", "Denver", 6, "80209", 39.7106434, -104.9875855, customer, "(303) 744-8531", "(303) 744-8532", 439, 0, 0, GetNextEmblem(), "7609");
            CreateCustomerStore("270 West Lincoln Ave, Anaheim, CA 92805", "Anaheim", 1, "92805", 33.8349477, -117.9176239, customer, "(714) 951-2365", "(714) 951-2366", 133, 0, 0, GetNextEmblem(), "2358");
            CreateCustomerStore("825 E. University, Tucson, AZ 85719", "Tucson", 5, "85719", 32.2316825, -110.9589969, customer, "(520) 525-8585", "(520) 525-8586", 115, 0, 0, GetNextEmblem(), "9759");
            CreateCustomerStore("50 West Jefferson St, Phoenix, AZ 85003", "Phoenix", 5, "85003", 33.4475173, -112.0742715, customer, "(602) 334-2000", "(602) 334-2001", 104, 0, 0, GetNextEmblem(), "1018");
            customer = GetNextCustomer();
            CreateCustomerStore("201 North Los Angeles St, Los Angeles, CA 90012", "Los Angeles", 1, "90012", 34.0525534, -118.2419713, customer, "(310) 258-9595", "(310) 258-9596", 129, 0, 0, GetNextEmblem(), "1521");
            CreateCustomerStore("821 The Alameda, San Jose, CA 95126", "San Jose", 1, "95126", 37.3320513, -121.9069036, customer, "(408) 291-4545", "(408) 291-4546", 123, 0, 0, GetNextEmblem(), "1491");
            CreateCustomerStore("1701 K St, Sacramento, CA 95814", "Sacramento", 1, "95814", 38.5769543, -121.4840101, customer, "(916) 858-7777", "(916) 858-7776", 107, 0, 0, GetNextEmblem(), "2294");
            CreateCustomerStore("7105 Central Ave NE, Albuquerque, NM 87112", "Albuquerque", 32, "87112", 35.076312, -106.567974, customer, "(208) 457-7451", "(208) 457-7452", 89, 0, 0, GetNextEmblem(), "5494");
            CreateCustomerStore("1425 West Lake Mead, Las Vegas, NV 89106", "Las Vegas", 29, "89106", 36.195158, -115.159665, customer, "(702) 321-3362", "(702) 321-3363", 114, 0, 0, GetNextEmblem(), "2547");
            CreateCustomerStore("75 Pringle Way, Reno, NV 89502", "Reno", 29, "89502", 39.5254815, -119.7991286, customer, "(775) 263-6999", "(775) 236-6998", 101, 0, 0, GetNextEmblem(), "3633");
            CreateCustomerStore("71 Horton Plaza, San Diego, CA 92101", "San Diego", 1, "92101", 32.714947, -117.16148, customer, "(619) 854-2223", "(619) 854-2224", 127, 0, 0, GetNextEmblem(), "8996");
            CreateCustomerStore("3707 N. Main St., Vancouver, WA 98663", "Vancouver", 47, "98663", 45.6485844, -122.6666137, customer, "(360) 328-8745", "(360) 328-8755", 0, 0, 0, GetNextEmblem(), "4222");
            CreateCustomerStore("1410 E. John St., Seattle, WA 98112", "Seattle", 47, "98112", 47.6204916, -122.3133063, customer, "(206) 125-4122", "(206) 125-4123", 0, 0, 0, GetNextEmblem(), "5578");
            CreateCustomerStore("E. 933 Mission Ave, Spokane, WA 99202", "Spokane", 47, "99202", 47.672313, -117.3948298, customer, "(509) 482-2733", "(509) 482-2734", 0, 0, 0, GetNextEmblem(), "3214");
            customer = GetNextCustomer();
            CreateCustomerStore("300 E. Wyoming Blvd, Casper, WY 82609", "Casper", 50, "82609", 42.8478326, -106.2723965, customer, "(307) 577-2855", "(307) 577-5856", 0, 0, 0, GetNextEmblem(), "4372");
            CreateCustomerStore("130 W. Lincoln, Anaheim, CA 92805", "Anaheim", 1, "92805", 33.8361754, -117.9151079, customer, "(714) 535-6266", "(714) 535-6269", 0, 0, 0, GetNextEmblem(), "6585");
            CreateCustomerStore("1303 Nw Lovejoy, Portland, OR 97209", "Portland", 37, "97209", 45.530206, -122.6846097, customer, "(503) 205-8454", "(503) 205-5455", 0, 0, 0, GetNextEmblem(), "9662");
            CreateCustomerStore("145 E. 18Th St., Eugene, OR 97401", "Eugene", 37, "97401", 44.0406856, -123.090853, customer, "(541) 683-5499", "(541) 683-5499", 0, 0, 0, GetNextEmblem(), "5545");
            CreateCustomerStore("1814 19Th St., Sacramento, CA 95814", "Sacramento", 1, "95814", 38.567982, -121.486028, customer, "(916) 492-2589", "(916) 492-2588", 0, 0, 0, GetNextEmblem(), "9945");
            CreateCustomerStore("100 S. 2Nd St., San Jose, CA 95113", "San Jose", 1, "95113", 37.3347943, -121.8875759, customer, "(408) 292-6352", "(408) 292-6355", 0, 0, 0, GetNextEmblem(), "8852");
            CreateCustomerStore("1342 N. Alvarado, Los Angeles, CA 90027", "Los Angeles", 1, "90027", 34.0796791, -118.2613266, customer, "(213) 483-5245", "(213) 483-5442", 0, 0, 0, GetNextEmblem(), "5536");
            CreateCustomerStore("1331 Speer Blvd, Denver, CO 80204", "Denver", 6, "80204", 39.737615, -104.997957, customer, "(303) 571-5566", "(303) 571-5567", 0, 0, 0, GetNextEmblem(), "4425");
            CreateCustomerStore("1750 W Uintah St, Colorado Springs, CO 80904", "Colorado Springs", 6, "80904", 38.8490964, -104.8471658, customer, "(719) 636-5043", "(719) 636-5042", 0, 0, 0, GetNextEmblem(), "7655");
            CreateCustomerStore("5230 W Franklin Rd, Boise, ID 83705", "Boise", 13, "83705", 43.6028666, -116.2464085, customer, "(208) 429-6400", "(208) 429-6401", 0, 0, 0, GetNextEmblem(), "2405");
            customer = GetNextCustomer();
            CreateCustomerStore("300 Lomas Blvd Nortth East, Albuquerque, NM 87102", "Albuquerque", 32, "87102", 35.089599, -106.64276, customer, "(208) 555-4425", "(208) 554-4266", 0, 0, 0, GetNextEmblem(), "1046");
            CreateCustomerStore("2540 S Maryland Pkwy, Las Vegas, NV 89109", "Las Vegas", 29, "89109", 36.1433715, -115.1351276, customer, "(702) 735-8928", "(702) 735-8929", 0, 0, 0, GetNextEmblem(), "6624");
            CreateCustomerStore("555 E Grant Rd, Tucson, AZ 85705", "Tucson", 5, "85705", 32.251626, -110.962451, customer, "(520) 622-1976", "(520) 622-1977", 0, 0, 0, GetNextEmblem(), "9298");
            CreateCustomerStore("100 Nw 20th Pl, Portland, OR 97209", "Portland", 37, "97209", 45.5240022, -122.693054, customer, "(503) 273-2004", "(503) 273-2004", 0, 0, 0, GetNextEmblem(), "7791");
            CreateCustomerStore("1401 Broadway, Seattle, WA 98122", "Seattle", 47, "98122", 47.6138098, -122.3217556, customer, "(206) 860-3818", "(206) 860-3812", 0, 0, 0, GetNextEmblem(), "4002");
            CreateCustomerStore("933 N Center St, Casper, WY 82601", "Casper", 50, "82601", 42.85977, -106.324844, customer, "(307) 265-1896", "(307) 265-1895", 0, 0, 0, GetNextEmblem(), "8183");
            CreateCustomerStore("1750 W Uintah St, Colorado Springs, CO 80904", "Colorado Springs", 6, "80904", 38.8490964, -104.8471658, customer, "(719) 636-5043", "(719) 636-5044", 0, 0, 0, GetNextEmblem(), "5981");
            CreateCustomerStore("455 S 500 E, Salt Lake City, UT 84102", "Salt Lake City", 44, "84102", 40.75939, -111.875396, customer, "(801) 328-6000", "(801) 328-6001", 411, 87000, 40000000, GetNextEmblem(), "4405");
            CreateCustomerStore("3036 E Thomas Rd, Phoenix, AZ 85016", "Phoenix", 5, "85016", 33.481445, -112.016595, customer, "(602) 468-9155", "(602) 468-9156", 362, 75000, 30000000, GetNextEmblem(), "3286");
            CreateCustomerStore("2030 E Lincoln Ave, Anaheim, CA 92806", "Anaheim", 1, "92806", 33.837602, -117.8885368, customer, "(714) 635-8880", "(714) 635-8882", 416, 95000, 44000000, GetNextEmblem(), "5519");
            customer = GetNextCustomer();
            CreateCustomerStore("1100 Lucretia Ave, San Jose, CA 95122", "San Jose", 1, "95122", 37.3299883, -121.8570109, customer, "(408) 279-3277", "(408) 279-3278", 379, 89000, 36000000, GetNextEmblem(), "2888");
            CreateCustomerStore("101 G St, San Diego, CA 92101", "San Diego", 1, "92101", 32.712027, -117.16333, customer, "(619) 595-1581", "(619) 595-1582", 429, 98000, 44500000, GetNextEmblem(), "8273");
            CreateCustomerStore("3625 Northgate Blvd, Sacramento, CA 95834", "Sacramento", 1, "95834", 38.6310089, -121.4769772, customer, "(916) 927-8560", "(916) 927-8560", 401, 90000, 39000000, GetNextEmblem(), "2851");
            CreateCustomerStore("2990 Mill St, Reno, NV 89502", "Reno", 29, "89502", 39.5170885, -119.7779656, customer, "(775) 323-5506", "(775) 323-5506", 379, 85000, 35000000, GetNextEmblem(), "6581");
            CreateCustomerStore("226 Valley River Ctr, Eugene, OR 97401", "Eugene", 37, "97401", 44.0693761, -123.1081188, customer, "(541) 343-0180", "(541) 343-0181", 366, 80000, 32000000, GetNextEmblem(), "6055");
            CreateCustomerStore("400 S Thor St, Spokane, WA 99202", "Spokane", 47, "99202", 47.6526412, -117.3617051, customer, "(509) 532-4000", "(509) 532-4000", 449, 105000, 45000000, GetNextEmblem(), "1810");
            CreateCustomerStore("2500 Columbia House Blvd, Vancouver, WA 98661", "Vancouver", 47, "98661", 45.6200605, -122.6455012, customer, "(360) 619-1700", "(360) 619-1701", 432, 100000, 46000000, GetNextEmblem(), "4324");
            CreateCustomerStore("402 6th Ave, Salt Lake City, UT 84103", "Salt Lake City", 44, "84103", 40.7761249, -111.8773297, customer, "(801) 328-1683", "(801) 328-1684", 115, 0, 0, GetNextEmblem(), "1071");
            CreateCustomerStore("1700 W 6th St, Los Angeles, CA 90017", "Los Angeles", 1, "90017", 34.0573113, -118.2699061, customer, "(213) 353-0920", "(213) 353-0921", 129, 0, 0, GetNextEmblem(), "4861");
            CreateCustomerStore("1689 Arden Way, Sacramento, CA 95815", "Sacramento", 1, "95815", 38.601935, -121.427554, customer, "(916) 923-9107", "(916) 923-9108", 121, 0, 0, GetNextEmblem(), "3535");
            customer = GetNextCustomer();
            CreateCustomerStore("5230 W Franklin Rd, Boise, ID 83705", "Boise", 13, "83705", 43.6028666, -116.2464085, customer, "(208) 429-6415", "(208) 429-6416", 124, 0, 0, GetNextEmblem(), "8019");
            CreateCustomerStore("1195 South Rock Blvd, Reno, NV 89502", "Reno", 29, "89502", 39.4983044, -119.7491416, customer, "(775) 857-2225", "(775) 857-2226", 118, 0, 0, GetNextEmblem(), "6146");
            CreateCustomerStore("417 Broadway E, Seattle, WA 98102", "Seattle", 47, "98102", 47.622525, -122.3213748, customer, "(206) 328-6920", "(206) 328-6920", 136, 0, 0, GetNextEmblem(), "6226");
            CreateCustomerStore("938 S Poplar St, Casper, WY 82601", "Casper", 50, "82601", 42.8407691, -106.3374062, customer, "(307) 473-2160", "(307) 473-2161", 113, 0, 0, GetNextEmblem(), "2962");
            CreateCustomerStore("3640 S 16th Ave, Tucson, AZ 85713", "Tucson", 5, "85713", 32.1801719, -110.9826615, customer, "(520) 624-6934", "(520) 624-6935", 126, 0, 0, GetNextEmblem(), "1621");
            CreateCustomerStore("1030 University Ave, San Diego, CA 92103", "San Diego", 1, "92103", 32.7485097, -117.1549203, customer, "(619) 298-2931", "(619) 298-2932", 137, 0, 0, GetNextEmblem(), "5369");
            CreateCustomerStore("3701 Constitution Ave Ne, Albuquerque, NM 87110", "Albuquerque", 32, "87110", 35.095426, -106.603197, customer, "(505) 256-9423", "(505) 256-9422", 137, 0, 0, GetNextEmblem(), "2392");
            CreateCustomerStore("1061 Lloyd Ctr, Portland, OR 97232", "Portland", 37, "97232", 45.5316593, -122.6546148, customer, "(503) 288-9554", "(503) 288-9555", 0, 0, 0, GetNextEmblem(), "6529");
            CreateCustomerStore("7700 Ne Highway 99, Vancouver, WA 98665", "Vancouver", 47, "98665", 45.6748052, -122.6641362, customer, "(360) 699-8116", "(360) 699-8117", 0, 0, 0, GetNextEmblem(), "5559");
            CreateCustomerStore("2802 E Pikes Peak Av, Colorado Springs, CO 80909", "Colorado Springs", 6, "80909", 38.8331826, -104.7753552, customer, "(719) 633-8623", "(719) 633-8624", 0, 0, 0, GetNextEmblem(), "7118");
            customer = GetNextCustomer();
            CreateCustomerStore("744 W Camelback Rd, Phoenix, AZ 85013", "Phoenix", 5, "85013", 33.5094169, -112.0830124, customer, "(602) 279-9001", "(602) 279-9002", 0, 0, 0, GetNextEmblem(), "4268");
            CreateCustomerStore("1093 Minnesota Ave, San Jose, CA 95125", "San Jose", 1, "95125", 37.3040475, -121.8971386, customer, "(408) 292-4455", "(408) 292-4456", 0, 0, 0, GetNextEmblem(), "2009");
            CreateCustomerStore("1155 E 9th Ave, Denver, CO 80218", "Denver", 6, "80218", 39.7309514, -104.9733599, customer, "(303) 832-5262", "(303) 832-5262", 0, 0, 0, GetNextEmblem(), "9224");
            CreateCustomerStore("850 S Rancho Dr, Las Vegas, NV 89106", "Las Vegas", 29, "89106", 36.161153, -115.173902, customer, "(702) 870-8494", "(702) 870-8495", 0, 0, 0, GetNextEmblem(), "1331");
            CreateCustomerStore("3333 W 11th Ave, Eugene, OR 97402", "Eugene", 37, "97402", 44.0493923, -123.1431096, customer, "(541) 484-4215", "(541) 484-4216", 0, 0, 0, GetNextEmblem(), "3594");
            CreateCustomerStore("4750 N Division St, Spokane, WA 99207", "Spokane", 47, "99207", 47.702709, -117.4091482, customer, "(509) 483-1424", "(509) 483-1425", 0, 0, 0, GetNextEmblem(), "6124");
            CreateCustomerStore("876 E 800 S, Salt Lake City, UT 84102", "Salt Lake City", 44, "84102", 40.7508157, -111.8661279, customer, "(801) 355-2801", "(801) 355-2802", 0, 0, 0, GetNextEmblem(), "5411");
            CreateCustomerStore("3030 Ne Weidler St, Portland, OR 97232", "Portland", 37, "97232", 45.5332981, -122.6351289, customer, "(503) 280-1315", "(503) 280-1316", 0, 0, 0, GetNextEmblem(), "2512");
            CreateCustomerStore("4750 N Division St, Spokane, OR 99207", "Spokane", 37, "99207", 47.702709, -117.4091482, customer, "(509) 483-1424", "(509) 483-1425", 0, 0, 0, GetNextEmblem(), "1631");
            CreateCustomerStore("1105 Leeward Dr, San Jose, CA 95122", "San Jose", 1, "95122", 37.3484135, -121.8306695, customer, "(408) 258-7455", "(408) 258-7456", 22, 2600, 630000, GetNextEmblem(), "8547");
            sqlExecutor.CommitChanges();
            customerStores = objectSpace.GetObjects<CustomerStore>();
        }
        private void CreateCustomerEmployees() {
            int malePictureMinNumber = 1;
            int malePictureMaxNumber = 29;
            int femalePictureMinNumber = 30;
            int femalePictureMaxNumber = 55;
            for(int i = 0; i < DataGeneratorConsts.CustomerEmployeeCount; i++) {
                bool isFemale = i % 2 == 0;
                string[] firstNames = isFemale ? DataGeneratorConsts.FemaleFirstNames : DataGeneratorConsts.MaleFirstNames;
                string firstName = GetRandomString(firstNames);
                string lastName = GetRandomString(DataGeneratorConsts.LastNames);
                string email = $"{firstName.ToLower()}.{lastName.ToLower()}@{DataGeneratorConsts.EmailServers[random.Next(DataGeneratorConsts.EmailServers.Length)]}";
                string phone = $"({random.Next(1, 1000):000}) {random.Next(1, 1000):000}-{random.Next(1000, 10000):0000}";
                int prefixCode = isFemale ? random.Next(2, 4 + 1) : random.Next(0, 1 + 1);
                int pictureMinNumber = isFemale ? femalePictureMinNumber : malePictureMinNumber;
                int pictureMaxNumber = isFemale ? femalePictureMaxNumber : malePictureMaxNumber;
                CreateCustomerEmployee(
                    firstName, lastName, prefixCode, phone, email,
                    GetPicture(random.Next(pictureMinNumber, pictureMaxNumber + 1)),
                    GetRandomCustomer(), GetRandomCustomerStore(),
                    GetRandomString(DataGeneratorConsts.Positions), GetRandomBool());
            }
            sqlExecutor.CommitChanges();
            customerEmployees = objectSpace.GetObjects<CustomerEmployee>();
        }
        private void CreateEvaluations() {
            var maxEvaluationAge = 5 * 365;
            var today = DateTime.Now.Date;
            for(int i = 0; i < DataGeneratorConsts.EvaluationCount; i++) {
                CreateEvaluation(
                    GetRandomString(DataGeneratorConsts.EvaluationSubjects),
                    GetRandomEmployee(), GetRandomEmployee(), today.AddDays(-random.Next(maxEvaluationAge)),
                    random.Next(0, 3 + 1), GetRandomString(DataGeneratorConsts.EvaluationDescriptions));
            }
            sqlExecutor.CommitChanges();
        }
        private void CreateProducts() {
            CreateProduct("HD Video Player", "2013-10-07", 1, GetRandomEmployee(), GetRandomEmployee(), 225, 0, 10, GetPicture(75), 110, 220, 330, 12.9, 4.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("SuperHD Video Player", "2013-12-01", 1, GetRandomEmployee(), GetRandomEmployee(), 150, 0, 25, GetPicture(76), 175, 275, 400, 9.4, 4.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("SuperPlasma 50", "2005-01-10", 0, GetRandomEmployee(), GetRandomEmployee(), 0, 0, 0, GetPicture(77), 1100, 1800, 2400, 84.1, 4.5, GetRandomEnumValue<ProductCategory>());
            CreateProduct("SuperLED 50", "2011-10-30", 1, GetRandomEmployee(), GetRandomEmployee(), 77, 0, 55, GetPicture(78), 775, 1100, 1600, 123.6, 5.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("SuperLED 42", "2012-09-15", 1, GetRandomEmployee(), GetRandomEmployee(), 445, 0, 0, GetPicture(79), 675, 1050, 1450, 118.1, 5.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("SuperLCD 55", "2010-08-01", 1, GetRandomEmployee(), GetRandomEmployee(), 345, 0, 5, GetPicture(80), 745, 1045, 1350, 126.0, 4.5, GetRandomEnumValue<ProductCategory>());
            CreateProduct("SuperLCD 42", "2010-07-01", 1, GetRandomEmployee(), GetRandomEmployee(), 210, 0, 20, GetPicture(81), 710, 999, 1200, 102.8, 4.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("SuperPlasma 65", "2008-12-01", 0, GetRandomEmployee(), GetRandomEmployee(), 0, 0, 0, GetPicture(82), 1800, 2900, 3500, 113.2, 3.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("SuperLCD 70", "2012-06-01", 1, GetRandomEmployee(), GetRandomEmployee(), 95, 0, 5, GetPicture(83), 2125, 3200, 4000, 118.3, 4.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("DesktopLED 21", "2012-06-01", 1, GetRandomEmployee(), GetRandomEmployee(), null, 425, 75, GetPicture(84), 75, 125, 175, 32.0, 4.5, GetRandomEnumValue<ProductCategory>());
            CreateProduct("DesktopLED 19", "2012-05-30", 1, GetRandomEmployee(), GetRandomEmployee(), 425, 0, 110, GetPicture(85), 70, 115, 165, 32.3, 5.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("DesktopLCD 21", "2010-03-31", 1, GetRandomEmployee(), GetRandomEmployee(), 210, 0, 60, GetPicture(86), 75, 120, 170, 34.0, 3.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("DesktopLCD 19", "2010-03-31", 1, GetRandomEmployee(), GetRandomEmployee(), 150, 0, 210, GetPicture(87), 68, 110, 160, 31.8, 5.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("Projector Plus", "2010-07-30", 1, GetRandomEmployee(), GetRandomEmployee(), null, 55, 10, GetPicture(88), 225, 400, 550, 15.8, 3.5, GetRandomEnumValue<ProductCategory>());
            CreateProduct("Projector PlusHD", "2012-12-01", 1, GetRandomEmployee(), GetRandomEmployee(), 110, 0, 90, GetPicture(89), 425, 600, 750, 8.7, 3.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("Projector PlusHT", "2013-01-15", 1, GetRandomEmployee(), GetRandomEmployee(), 0, 75, 57, GetPicture(90), 725, 900, 1050, 8.8, 4.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("ExcelRemote IR", "2012-08-01", 1, GetRandomEmployee(), GetRandomEmployee(), 650, 0, 190, GetPicture(91), 55, 105, 150, 1.1, 5.0, GetRandomEnumValue<ProductCategory>());
            CreateProduct("ExcelRemote Bluetooth", "2012-09-01", 1, GetRandomEmployee(), GetRandomEmployee(), 310, 0, 0, GetPicture(92), 85, 135, 180, 1.0, 4.5, GetRandomEnumValue<ProductCategory>());
            CreateProduct("ExcelRemote IP", "2012-10-01", 1, GetRandomEmployee(), GetRandomEmployee(), 0, 325, 225, GetPicture(93), 105, 155, 200, 1.5, 3.0, GetRandomEnumValue<ProductCategory>());
            sqlExecutor.CommitChanges();
            products = objectSpace.GetObjects<Product>();
        }
        private void CreateProductCatalogs() {
            // GetNextProduct - returns the next customer in the list, cycling through the list as needed.
            int productIndex = 0;
            var GetNextProduct = () => {
                var product = products[productIndex];
                productIndex++;
                if(productIndex >= products.Count) {
                    productIndex = 0;
                }
                return product;
            };
            // Create the ProductCatalog objects using pdf-files taken from resources.
            int pdfFileIndex = 0;
            for(int i = 0; i < DataGeneratorConsts.ProductCatalogCount; i++) {
                CreateProductCatalog(GetNextProduct(), GetPdfFileData(pdfFileIndex));
                pdfFileIndex++;
                if(pdfFileIndex >= DataGeneratorConsts.PdfFileCount) {
                    pdfFileIndex = 0;
                }
            }
            sqlExecutor.CommitChanges();
            productCatalogs = objectSpace.GetObjects<ProductCatalog>();
        }
        private void CreateProductImages() {
            var productImageCount = 4;
            foreach(var product in products) {
                for(int i = 0; i < productImageCount; i++) {
                    CreateProductImage(product, GetPicture(random.Next(91, 112 + 1)));
                }
            }
            objectSpace.CommitChanges();
        }
        private void CreateEmployeeTasks() {
            var maxEmployeeTaskAge = 1 * 365;
            var employeeTaskAges = GetSortedInts(DataGeneratorConsts.EmployeeTaskCount, 0, maxEmployeeTaskAge);
            var today = DateTime.Now.Date;
            for(int i = 0; i < DataGeneratorConsts.EmployeeTaskCount; i++) {
                var employeeTaskSubject = DataGeneratorConsts.EmployeeTaskSubjects[i];
                var startDate = today.AddDays(employeeTaskAges[i] - maxEmployeeTaskAge);
                var dueDate = startDate.AddDays(random.Next(1, 30 + 1));
                var reminderDateTime = dueDate.AddDays(-1);
                var status = GetRandomEnumValue<EmployeeTaskStatus>();
                var priority = GetRandomEnumValue<EmployeeTaskPriority>();
                var followUp = GetRandomEnumValue<EmployeeTaskFollowUp>();
                CreateEmployeeTask(employeeTaskSubject, GetStringByIndex(DataGeneratorConsts.EmployeeTaskDescriptions, i),
                    startDate, dueDate, status, priority, GetRandomBool(), reminderDateTime, GetEmployeeById(i),
                    GetEmployeeById(i + 1), GetRandomCustomerEmployee(), followUp, GetRandomBool(),
                    GetStringByIndex(DataGeneratorConsts.EmployeeTaskCategories, i), GetRandomBool(), random.Next(0, 100 + 1));
            }
            sqlExecutor.CommitChanges();
            employeeTasks = objectSpace.GetObjects<EmployeeTask>();
        }
        private void CreateTaskAttachedFiles() {
            for(int i = 0; i < DataGeneratorConsts.TaskAttachedFilesCount; i++) {
                var productCatalog = GetRandomProductCatalog();
                var fileID = CreateFileData($"{productCatalog.Product.Name}.pdf", productCatalog.PDF);
                CreateTaskAttachedFile(GetRandomEmployeeTask(), fileID);
            }
            objectSpace.CommitChanges();
        }
        private void CreateCustomerCommunications() {
            var maxCommunicationsAge = 3 * 365;
            var today = DateTime.Now.Date;
            for(int i = 0; i < DataGeneratorConsts.CustomerCommunicationCount; i++) {
                CreateCustomerCommunication(GetRandomEmployee(), GetRandomCustomerEmployee(),
                    today.AddDays(-random.Next(maxCommunicationsAge)),
                    GetRandomString(DataGeneratorConsts.CustomerCommunicationTypes),
                    GetRandomString(DataGeneratorConsts.CustomerCommunicationPurposes));
            }
            sqlExecutor.CommitChanges();
        }
        private void CreateOrdersAndOrderItems() {
            var maxOrderAge = 3 * 365;
            var maxOrderItemCount = 5;
            var maxProductUnitCount = 25;
            var discountPercentages = new List<decimal>([0, 0, 0, 0, 0, 5, 10, 15, 20, 25]);
            var invoiceNumbers = GetUniqueSortedInts(DataGeneratorConsts.OrderCount, 1, 100000);
            var orderAges = GetSortedInts(DataGeneratorConsts.OrderCount, 0, maxOrderAge);
            var today = DateTime.Now.Date;
            for(int i = 0; i < DataGeneratorConsts.OrderCount; i++) {
                // Order.
                var order = CreateOrder(
                    invoiceNumbers[i].ToString("0000000"), today.AddDays(orderAges[i] - maxOrderAge),
                    GetRandomEnumValue<OrderShipMethod>(), GetRandomEnumValue<ShipmentStatus>(),
                    GetRandomEnumValue<ShipmentCourier>(),
                    GetRandomEmployee(), GetRandomCustomer()
                );
                // Order Items.
                int orderItemCount = random.Next(1, maxOrderItemCount + 1);
                for(int j = 0; j < orderItemCount; j++) {
                    CreateOrderItem(
                        order, GetRandomProduct(),
                        random.Next(1, maxProductUnitCount + 1),
                        discountPercentages[random.Next(0, discountPercentages.Count)]
                    );
                }
            }
            sqlExecutor.AddCustomSql("UPDATE [Orders] SET [SaleAmount] = (SELECT SUM([Total]) FROM [OrderItems] where [OrderID] = [Orders].[ID] and [GCRecord] = 0)");
            sqlExecutor.AddCustomSql("UPDATE [Orders] SET [TotalAmount] = [SaleAmount] + [ShippingAmount]");
            sqlExecutor.AddCustomSql("UPDATE [Orders] SET [OrderTerms] = (CASE WHEN (round(SaleAmount, 0) % 3)=0 THEN @p0 WHEN (round(SaleAmount, 0) % 3)=1 THEN @p1 ELSE NULL END)",
                DataGeneratorConsts.OrderTerms[0],
                DataGeneratorConsts.OrderTerms[1]);
            sqlExecutor.CommitChanges();
        }
        private void CreateQuotesAndQuoteItems() {
            var maxQuoteAge = 3 * 365;
            var maxQuoteItemCount = 5;
            var maxProductUnitCount = 25;
            var discountPercentages = new List<decimal>([0, 0, 0, 0, 0, 5, 10, 15, 20, 25]);
            var invoiceNumbers = GetUniqueSortedInts(DataGeneratorConsts.QuoteCount, 3000, 30000);
            var quoteAges = GetSortedInts(DataGeneratorConsts.QuoteCount, 0, maxQuoteAge);
            var today = DateTime.Now.Date;
            for(int i = 0; i < DataGeneratorConsts.QuoteCount; i++) {
                // Quote.
                var quote = CreateQuote(
                    invoiceNumbers[i].ToString("0000000"), GetRandomCustomer(), GetRandomCustomerStore(),
                    GetRandomEmployee(), today.AddDays(quoteAges[i] - maxQuoteAge), random.NextDouble()
                );
                // Quote Items.
                int quoteItemCount = random.Next(1, maxQuoteItemCount + 1);
                for(int j = 0; j < quoteItemCount; j++) {
                    CreateQuoteItem(
                        quote, GetRandomProduct(),
                        random.Next(1, maxProductUnitCount + 1),
                        discountPercentages[random.Next(0, discountPercentages.Count)]
                    );
                }
            }
            sqlExecutor.AddCustomSql("UPDATE [Quotes] SET [Total] = (SELECT SUM([Total]) from [QuoteItems] WHERE [QuoteID] = [Quotes].[ID] AND [GCRecord] = 0)");
            sqlExecutor.AddCustomSql("UPDATE [Quotes] SET [SubTotal] = [Total] + [ShippingAmount]");
            sqlExecutor.CommitChanges();
        }

        internal DataGenerator(IObjectSpace objectSpace) {
            this.objectSpace = objectSpace;
            sqlExecutor = new SqlExecutor(objectSpace);
        }
        public void Dispose() {
            sqlExecutor.Dispose();
        }
        internal void Execute() {
            if(objectSpace.GetObjectsCount(typeof(Customer), null) == 0) {
                CreateStates();
                CreatePictures();
                CreateEmblems();
                CreateProbations();
                CreateEmployees();
                CreateCustomers();
                CreateCustomerStores();
                CreateCustomerEmployees();
                CreateEvaluations();
                CreateProducts();
                CreateProductCatalogs();
                CreateProductImages();
                CreateEmployeeTasks();
                CreateTaskAttachedFiles();
                CreateCustomerCommunications();
                CreateOrdersAndOrderItems();
                CreateQuotesAndQuoteItems();
            }
        }
    }
}
