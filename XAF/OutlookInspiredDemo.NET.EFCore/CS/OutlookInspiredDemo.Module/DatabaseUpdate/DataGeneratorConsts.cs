namespace OutlookInspiredDemo.Module.DatabaseUpdate {
    public class DataGeneratorConsts {
        public static int PictureCount = 112;
        public static int PdfFileCount = 19;
        public static int CustomerEmployeeCount = 600;
        public static int EvaluationCount = 250;
        public static int EmployeeTaskCount => EmployeeTaskSubjects.Length;
        public static int ProductCatalogCount = 25;
        public static int CustomerCommunicationCount = 100;
        public static int TaskAttachedFilesCount = 100;
#if EASYTEST
        public static int OrderCount = 100;
        public static int QuoteCount = 30;
#else
        public static int OrderCount = 55000;
        public static int QuoteCount = 10000;
#endif
        public static string[] ProbationReasons = {
            "Tardiness", "Sloppy Work", "Poor Performance", "Failure to Follow-Up"
        };
        public static string[] CityNames = {
            "Los Angeles", "Anaheim", "San Diego", "San Jose", "Las Vegas", "Reno", "Denver",
            "Casper", "Salt Lake City", "Phoenix", "Seattle", "Spokane", "Portland", "Eugene",
            "Sacramento", "Boise", "Tucson", "Colorado Springs", "Albuquerque", "Vancouver"
        };
        public static string[] MaleFirstNames = {
            "Aaron", "Abraham", "Albert", "Alexander", "Alfonso", "Allan", "Alvaro", "Alvin", "Andres",
            "Andrew", "Anthony", "Antony", "Arden", "Ardis", "Ariel", "Arthur", "Austin", "Barnett",
            "Barry", "Barthol", "Benedict", "Benjamin", "Benton", "Billy", "Bob", "Boyd", "Brandon",
            "Brett", "Brian", "Buddy", "Burton", "Calan", "Caleb", "Carlin", "Casper", "Cedric", "Charles",
            "Chase", "Christopher", "Claudio", "Clifford", "Cobbler", "Coleman", "Colin", "Colton", "Conrad",
            "Cooper", "Cory", "Craig", "Curtis", "Daniel", "Darren", "David", "Dean", "Demetrius", "Dennis",
            "Diego", "Domenic", "Donald", "Dylan", "Edmund", "Edwin", "Elijah", "Ellsworth", "Elroy", "Ericson",
            "Ernest", "Erwin", "Ethan", "Evan", "Finneas", "Fitzwilliam", "Forrest", "Francesco", "Frank", "Fred",
            "Gabriele", "Gavin", "George", "Gerald", "Gilbert", "Glenward", "Goldus", "Grant", "Granville",
            "Gregory", "Guy", "Harold", "Hayden", "Hobert", "Howard", "Hoyt", "Hugo", "Hunter", "Ira", "Irving",
            "Issac", "Jackson", "Jacob", "James", "Jaques", "Jared", "Jason", "Jasper", "Javier", "Jean-Luc",
            "Jeffrey", "Jenson", "Jeremy", "Jerry", "Jimmy", "Joe", "Joel", "John", "Jonas", "Jonathan",
            "Jordy", "Jose", "Joseph", "Joshua", "Juan", "Julio", "Justin", "Keith", "Kendall", "Kenneth",
            "Kevin", "Kyle", "Lance", "Lane", "Laurence", "Leonardo", "Leonel", "Leroy", "Lester", "Liam",
            "Lino", "Lorenzo", "Lowell", "Lucas", "Lucenzo", "Luis", "Luke", "Maddox", "Marcelo", "Mario",
            "Marshall", "Martin", "Marvin", "Matthew", "Mauricio", "Maximillin", "Maxwell", "Micah", "Michael",
            "Milan", "Moses", "Muir", "Nathan", "Neil", "Nelson", "Neville", "Nicolas", "Nikolai", "Noah",
            "Norman", "Othello", "Otis", "Parker", "Paul", "Paulis", "Peter", "Phillipe", "Piers", "Polk",
            "Quincy", "Ralphy", "Randal", "Raphael", "Raymond", "Renaldo", "Rich", "Richard", "Richie", "Rick",
            "Ricky", "Rigoberto", "Robert", "Roderick", "Rodney", "Roger", "Rolf", "Roman", "Rubius",
            "Rutheford", "Ryan", "Ryder", "Salvatore", "Samuel", "Santos", "Scott", "Scottie", "Sean",
            "Sebastian", "Seth", "Sherlock", "Simon", "Sonny", "Spencer", "Stephen", "Steven", "Stewart",
            "Tanner", "Taylor", "Theirry", "Theodore", "Thomas", "Tim", "Toby", "Todd", "Tomas", "Trenton",
            "Trevor", "Troy", "Tyree", "Victor", "Vincent", "Vito", "Walker", "Walter", "Warren", "Weldon",
            "Wesley", "Weston", "Wilber", "Wilfredo", "William", "Wilmer", "Xavier", "Zachary"
        };
        public static string[] FemaleFirstNames = {
            "Abigail", "Adele", "Adrianne", "Aja", "Alanna", "Alessandra", "Alexandra", "Alisha", "Alleen",
            "Allie", "Allison", "Amanda", "Amelia", "Analisa", "Andrea", "Angela", "Angelica", "Angeline",
            "Annabell", "Annemarie", "April", "Arlette", "Arlyne", "Arvilla", "Ashley", "Ashlie", "Audrey",
            "Augusta", "Avaline", "Azucena", "Barbara", "Beatris", "Bella", "Bernadette", "Bethel", "Beverley",
            "Breanna", "Brenna", "Briana", "Brittanie", "Brittany", "Bronwyn", "Brook", "Camber", "Camella",
            "Cara", "Caridad", "Carmella", "Carol", "Carola", "Caroline", "Cassandra", "Cassidy", "Cathy",
            "Cecily", "Celestina", "Charita", "Charlena", "Charlene", "Chelsey", "Chere", "Cheryl", "Chloe",
            "Christal", "Christina", "Claribel", "Clarie", "Claudia", "Coraline", "Crissy", "Daisy", "Danica",
            "Dannette", "Darleen", "Darlene", "Dawna", "Deanna", "Deborah", "Delanie", "Delora", "Denice",
            "Desiree", "Diane", "Diedre", "Donetta", "Donya", "Dorothy", "Dortha", "Drucill", "Edith",
            "Eilene", "Eladia", "Eleanora", "Elina", "Elinore", "Elisa", "Elizabeth", "Ellen", "Elsa",
            "Emeline", "Emily", "Essie", "Esta", "Evalyn", "Evelyn", "Ewa", "Faith", "Fannie", "Felicity",
            "Fernande", "Fiona", "Florance", "Frances", "Gabrielle", "Genny", "Gigi", "Gilde", "Ginger",
            "Giovanna", "Gladis", "Glendora", "Grace", "Graciela", "Gwenda", "Halley", "Hannah", "Heather",
            "Hilda", "Holliday", "Hope", "Irene", "Irina", "Isebella", "Jacqueline", "Janae", "Janet",
            "Janette", "Janis", "Jannie", "Jeanette", "Jeanmarie", "Jeannine", "Jenell", "Jennifer", "Jessica",
            "Jessie", "Joanna", "Joella", "Jonell", "Joselyn", "Josephine", "Joycelyn", "Juana", "Julie",
            "Juliette", "Katelyn", "Katherine", "Kathryn", "Katrice", "Kayce", "Kaycee", "Keeley", "Keisha",
            "Khalilah", "Kimberly", "Krista", "Kristine", "Kyla", "Kylie", "Lauren", "Laurie", "Le", "Leann",
            "Leanne", "Leia", "Lelia", "Leota", "Leticia", "Libby", "Lida", "Lila", "Lillian", "Lily", "Linda",
            "Linsey", "Lisa", "Lolita", "London", "Lorene", "Loria", "Lucile", "Lydia", "Lynsey", "Madison",
            "Majorie", "Mand", "Margaret", "Marguerita", "Margurite", "Marian", "Mariann", "Marina", "Markita",
            "Marline", "Marylee", "Matilda", "Maude", "May", "Meagan", "Melanie", "Melinda", "Melissa",
            "Meredith", "Meridith", "Milda", "Millicent", "Minna", "Minnie", "Moriah", "Nadine", "Nancy",
            "Nannette", "Naomi", "Natalie", "Nelle", "Nelly", "Nerieda", "Noreen", "Norine", "Olivia", "Ona",
            "Ossie", "Paige", "Pamela", "Patrice", "Paulene", "Penelope", "Pinkie", "Pippa", "Polly", "Rachele",
            "Raina", "Rashida", "Rebecca", "Regine", "Rheba", "Rhona", "Risa", "Rivka", "Rosalie", "Rosalind",
            "Roseann", "Rosita", "Roxanna", "Sabine", "Salina", "Sally", "Sandra", "Sara", "Saundra", "Sebrina",
            "Selma", "Shantell", "Sharleen", "Shelia", "Shenita", "Sherice", "Sherill", "Solia", "Sophia",
            "Sunlan", "Sunlin", "Susannah", "Susanne", "Susuanne", "Sydney", "Taisha", "Tamika", "Tamiko",
            "Tanya", "Tasha", "Tatiana", "Teresa", "Tesha", "Therese", "Tina", "Tinisha", "Toi", "Tracey",
            "Tricia", "Una", "Valerie", "Vanessa", "Vanette", "Venus", "Verda", "Vernettta", "Vicky",
            "Victoria", "Viola", "Virginia", "Vivien", "Vivienne", "Wanda", "Wendy", "Willetta", "Wilomina", "Yuriah"
        };
        public static string[] LastNames = {
            "Aber", "Abler", "Abrams", "Acey", "Agostini", "Ahrens", "Akana", "Alber", "Allene", "Aller",
            "Ashmore", "Atson", "Auslander", "Ausmus", "Averett", "Averitt", "Ayers", "Bacher", "Bailey",
            "Baker", "Balling", "Ballis", "Bandy", "Banh", "Baris", "Barns", "Bash", "Batty", "Bayless",
            "Behn", "Bell", "Benning", "Bergh", "Berme", "Berry", "Bert", "Biggers", "Biles", "Bitner",
            "Black", "Blanke", "Board", "Boes", "Bones", "Boros", "Borton", "Bosio", "Bottom", "Bourque",
            "Bovee", "Bower", "Bowker", "Bowler", "Bradt", "Bridgewater", "Brighton", "Broe", "Bruch", "Budd",
            "Bund", "Burg", "Burgess", "Burket", "Burks", "Burns", "Bushee", "Butterfield", "Butters",
            "Buzzard", "Cabana", "Cade", "Cadwell", "Cahoon", "Camaren", "Campas", "Campbell", "Canian",
            "Cape", "Carlo", "Carr", "Cashin", "Cauna", "Cedeno", "Chadd", "Chain", "Champion", "Charlile",
            "Chastain", "Chilton", "Cho", "Cianci", "Clark", "Clegg", "Clemmer", "Clemons", "Coffman", "Cola",
            "Collison", "Commodore", "Constant", "Corkill", "Cornwall", "Cortese", "Crafts", "Crain",
            "Cripps", "Croce", "Croslin", "Crossley", "Cruiser", "Cuenca", "Cupp", "Dafoe", "Dallman",
            "Danby", "Danko", "Darcy", "Davies", "Davy", "Deboer", "Delauna", "Delay", "Delono", "Deramus",
            "Desrose", "Devino", "Diablo", "Diamond", "Dickens", "Doom", "Dowd", "Dower", "Dragner", "Drane",
            "Duhe", "Duley", "Dulin", "Dunaway", "Duplas", "Dwyer", "Dyer", "Dyson", "Eaddy", "Eastridge",
            "Edlin", "Edlund", "Eggleton", "Emery", "Emia", "Evanoff", "Everetts", "Ewin", "Farlow", "Fausto",
            "Faye", "Feathers", "Felker", "Felt", "Felty", "Fergus", "Ferros", "Fieder", "Fiorini", "Fireston",
            "Fisher", "Flannery", "Fontana", "Foppe", "Ford", "Forgey", "Forkley", "Foulks", "Foxworth",
            "Frasier", "Freel", "Freer", "Frier", "Fu", "Gambill", "Gang", "Garey", "Garibay", "Garsen",
            "Gartner", "Gatts", "Gaulin", "Gayman", "Geesey", "Gerson", "Gibson", "Giest", "Gillion", "Giroir",
            "Gisler", "Gleeson", "Glines", "Glover", "Gobert", "Gorham", "Goven", "Graham", "Gray",
            "Gregorich", "Grignon", "Grissom", "Gritton", "Groski", "Grottie", "Guener", "Guenther",
            "Guilford", "Gunnell", "Hadley", "Haggert", "Hall", "Haller", "Hamble", "Hanscorn", "Harnage",
            "Haskett", "Hayward", "Hazard", "Hazell", "Hazelwood", "Heels", "Helm", "Henalt", "Henderson",
            "Herter", "Heston", "Heyman", "Hill", "Hitt", "Hoage", "Holcombe", "Hollis", "Holmes", "Holsten",
            "Holt", "Honnot", "Hoth", "Hott", "Houpt", "Howle", "Howse", "Huang", "Huber", "Hudson", "Hue",
            "Huffsetter", "Hughes", "Hughley", "Hurt", "Hyman", "Iler", "Imai", "Ince", "Ishida", "Jim",
            "Johnson", "Johnston", "Jones", "Jun", "Jurgens", "Kamin", "Kao", "Karlin", "Keesling", "Kenison",
            "Kerr", "Keys", "Kimberg", "Kitzman", "Kloster", "Knicely", "Knox", "Kress", "Krouse", "Kulas",
            "Kulig", "Labuda", "Lage", "Lamas", "Langley", "Lannon", "Laporte", "Lattea", "Lear", "Lee", "Leeks",
            "Leggio", "LeMahs", "Lenk", "Lennon", "Levell", "Lewis", "Li", "Lind", "Liner", "Lipp", "Littlepage",
            "Loar", "Locasio", "Locker", "Longwell", "Loss", "Loucks", "Lunday", "Lyman", "Lynch", "Macdonald",
            "Mackay", "Maclennan", "Mah", "Mahn", "Mangold", "Mardis", "Maroon", "Marro", "Martins", "Martone",
            "Mass", "Masters", "Mathena", "Matter", "Matzke", "Mayes", "Mayweather", "Mazer", "Mcdonald",
            "Mcferron", "McGrath", "Mclare", "Mclean", "Mclees", "Mcmullan", "Mcnair", "McVicker", "Melon",
            "Mesas", "Millen", "Miller", "Mills", "Mingle", "Mitchell", "Mixon", "Molder", "Molive", "Monroe",
            "Monte", "Montz", "Moose", "Morrison", "Moye", "Mullin", "Mulloy", "Munich", "Murdoch", "Mure",
            "Murry", "Musick", "Mutch", "Nagler", "Napier", "Nash", "Neeld", "Neilson", "Neubauer", "Neumann",
            "Newman", "Newson", "Noffsinger", "Nolan", "Norred", "North", "Notting", "Ogan", "Okane", "Olden",
            "Orsini", "Ory", "Oswald", "Overby", "Page", "Paines", "Palencia", "Paley", "Pallas", "Pantis",
            "Parks", "Parr", "Parrent", "Parsons", "Partin", "Partlow", "Pasha", "Patton", "Peabody", "Pearl",
            "Pearsall", "Pell", "Pendelton", "Peoples", "Pepper", "Pera", "Pero", "Perotti", "Piatt", "Pickard",
            "Pierce", "Pierro", "Piesall", "Pike", "Pilar", "Pines", "Plemmons", "Pokes", "Politt", "Pond",
            "Port", "Powell", "Powers", "Prahl", "Pregg", "Pressey", "Prior", "Procter", "Profit", "Prosser",
            "Pruett", "Prum", "Purpura", "Racca", "Race", "Rackers", "Rahe", "Ramsey", "Re", "Redmon", "Reeves",
            "Rester", "Rex", "Rexia", "Reynold", "Ridgley", "Rigerman", "Riggin", "Rinker", "Risch", "Rizzuto",
            "Roark", "Robbs", "Roberge", "Roberts", "Rocca", "Rocker", "Roosa", "Rothchild", "Ruano", "Ruibe",
            "Russell", "Saito", "Sakai", "Sampson", "Sands", "Sapien", "Schafer", "Schlater", "Schlicher",
            "Schrage", "Scofield", "Seawood", "Seery", "Segundo", "Senna", "Senner", "Sepeda", "Sessler",
            "Settles", "Severson", "Sharp", "Sheer", "Shepard", "Shoener", "Shope", "Short", "Shotts", "Shotz",
            "Shultz", "Shutts", "Siam", "Siems", "Simons", "Sindelar", "Sisler", "Sitz", "Skinner", "Skywalker",
            "Slater", "Smalls", "Smith", "Soles", "Solo", "Sorge", "Sotis", "Sparkman", "Sporks", "Springer",
            "Sprinkle", "Stake", "Stein", "Stellhorn", "Stenton", "Stiver", "Stodala", "Stoddard", "Stott",
            "Stucker", "Stutz", "Summelin", "Summerall", "Sweetland", "Szabo", "Tagle", "Tait", "Tallent",
            "Tatom", "Teamer", "Teeter", "Thach", "Thistle", "Thoman", "Thomasson", "Thronell", "Tickle",
            "Tidd", "Toe", "Topper", "Tosanna", "Toscano", "Townsend", "Toy", "Trask", "Treloar", "Tremper",
            "Tribble", "Trickett", "Trollinger", "Turner", "Tusa", "Tutson", "Twomey", "Tyus", "Ulmann",
            "Underwood", "Valenza", "Vanatta", "Vandey", "Vasquez", "Velarde", "Verner", "Verville", "Vessels",
            "Vester", "Via", "Vina", "Volkman", "Voris", "Vorpar", "Voss", "Wang", "Wanke", "Wasinger", "Wasser",
            "Weese", "Weesner", "Welch", "White", "Whitmore", "Whitting", "Wicks", "Wilding", "Wilson", "Woods",
            "Wykoff", "Wyland", "Wymore", "Wynne", "Yerds", "Yohe", "Young", "Zamor", "Zigler"
        };
        public static string[] Positions = {
            "Assistant Manager", "Buyer", "Clerk", "Manager"
        };
        public static string[] EmailServers = {
            "nowebsitesupermart.com", "nowebsiteultimategadget.com", "nowebsitemusic.com", "nowebsitetomsclub.com",
            "nowebsitepremierbuy.com", "nowebsiteelectrixmax.com", "nowebsiteacme.com", "nowebsiteshack.com",
            "nowebsiteemart.com", "nowebsitedepot.com", "nowebsitevideoemporium.com", "nowebsitecircuittown.com",
            "nowebsiteclicker.com", "nowebsitezonetoys.com", "nowebsiteamerica.com", "nowebsitescreenshop.com",
            "nowebsitebraeburn.com", "nowebsitepriceco.com", "nowebsitewalters.com", "nowebsiteezstop.com",
        };
        public static string[] EmployeeTaskSubjects = {
            "1Q Travel Spend Report", "2020 Brochure Designs", "2020 QA Strategy Report", "2020 Training Events", "Analyze Support Traffic for 2020",
            "Approval on Converting to New HDMI Specification", "Approve Benefits Upgrade Package", "Approve Hiring of John Jeffers", "Approve New Online Marketing Strategy", "Approve Overtime for HR",
            "Approve Overtime Pay", "Approve Personal Computer Upgrade Plan", "Approve Rental of Forklift", "Approve Salary Increase Request", "Approve Vacation Request Form",
            "Approve Vacation Request", "Approve Website Launch", "Book Flights to San Fran for Sales Trip", "Brochure Design Review", "Budget Reports",
            "Business Cards", "Choose between PPO and HMO Health Plan", "Classroom Size", "Code Review - New Automation Server", "Collect Customer Reviews for Website",
            "Comment on Revenue Projections", "Complete Shipper Selection Form", "Confirm Availability for Sales Meeting", "Contact Customers for Video Interviews", "Contact ISP and Discuss Payment Options",
            "Create 2019 Sales Report", "Create 2020 R&D Plans", "Create Icons for Website", "Create New Installer for Company Wide App Deployment", "Create New Product Pages",
            "Create New Shipping Return Labels", "Create New Shopping Cart", "Create New Spike for Automation Server", "Create Report on Customer Feedback", "Create Training Course for New TVs",
            "Customer Feedback Report Analysis", "Decide on Mobile Devices to Use in the Field", "Deliver R&D Plans for 2020", "Determine New Online Marketing Strategy", "Direct vs Online Sales Comparison Report",
            "Discuss Product Giveaways with Management", "Distribute Training Material to Support Staff", "Email Test Report on New Products", "Engineering Dept Budget Request Report", "Estimate Time Required to Touch-Enable Apps",
            "Feedback on New Training Course", "Final Budget Review", "Fix Synchronization Issues", "Follow Up Email with Recent Online Purchasers", "Follow up with East Coast Stores",
            "Follow up with West Coast Stores", "Free Up Space for New Application Set", "Get Design for Shipping Return Labels", "Get New Frequent Flier Account", "Give Final Approval for Refunds",
            "Give Final Approval to Rent Forklift", "Google AdWords Strategy", "Health Insurance Notification", "Install New Database", "Install New Router in Dev Room",
            "IT Dept Budget Request Report", "Launch New Website", "Leads Generated from Atlanta", "Lunch Potluck", "Mail New Leads for Follow Up",
            "Make Travel Arrangements for Sales Trip to San Francisco", "Materials Needed for On-Site Event", "Missing Signatures", "Move Inventory to New Warehouse", "Move Packaging Materials to New Warehouse",
            "NDA Revision", "New Brochures", "New Online Marketing Strategy", "New Shipping Labels", "New Warehourse",
            "Non-Compete Agreements", "Northwest Territory Customers", "Online Retail Purchasers", "Online Sales Report", "Online Video Content",
            "Overtime Approval Guidelines", "Per Diem", "Pickup Packages from the Warehouse", "Prepare 2020 Financial", "Prepare 2020 Marketing Plan",
            "Prepare Product Recall Report", "Prepare Shipping Cost Analysis Report", "Prepare Year-End Support Summary Report", "Provide Feedback on Shippers", "Provide New Artwork to Support Team",
            "Provide New Health Insurance Docs", "PSD Needed For Shipping Labels", "PSD needed for Shipping Return Labels", "Publish New Art on the Server", "Purchase 2 New Remotes",
            "Recall Rebate Form", "Refund Request Template", "Replace Desktops on the 3rd Floor", "Replace Old Artwork with New Artwork", "Report on Retail Sales Strategy for 2021",
            "Report on the State of Engineering Dept", "Report on Tranistion to Touch-Based Apps", "Reprint All Shipping Labels", "Request Bandwidth Increase from ISP", "Reschedule Sales Team Meeting",
            "Resubmit Request for Expense Reimbursement", "Retail Sales Meeting", "Return Merchandise Report", "Review 2019 Sales Report and Approve 2020 Plans", "Review Articles",
            "Review Automation App", "Review Benefits", "Review Changes to Health Insurance Coverage", "Review Complaint Reports", "Review Customer Feedback Report",
            "Review Health Insurance Options Under the Affordable Care Act", "Review HR Budget Company Wide", "Review Issue Report and Provide Workarounds", "Review New Customer Follow Up Plan", "Review New HDMI Specification",
            "Review New Product Pages", "Review New Training Material", "Review Online Sales Report", "Review Overtime Report", "Review Product Recall Report by Engineering Team",
            "Review PSDs for New Website", "Review Revenue Projections", "Review Site Up-Time Report", "Review Training Content", "Review Training Course for any Ommissions",
            "Review Training Manual - First Draft", "Review Website Complaint Reports", "Rollout New Touch-Enabled WinForms Apps", "Rollout of New Website and Marketing Brochures", "Sales Dept Budget Request Report",
            "Sales Report by Territory", "Scan Health Insurance Forms", "Schedule Conf Call with SuperMart", "Schedule Meeting with Sales Team", "Select Preferred Shipper",
            "Send 2 Remotes for Giveaways", "Send Email to Customers about Recall", "Send Monthly Invoices from Shippers", "Send Receipts for all Flights Last Month", "Send Territory Sales Breakdown",
            "Ship 2 Remotes Priority to Clark Morgan", "Ship Brochures to Todd Hoffman", "Ship New Brochures to Field", "Shipping Label Artwork", "Sign Health Insurance Forms",
            "Sign Updated NDA", "Site Up-Time Report", "Specs for Automation App", "Specs for New Shipping Label", "Staff Productivity Report",
            "State of Operations Report", "Submit Customer Follow Up Plan Feedback", "Submit D&B Number to ISP for Credit Approval", "Submit New W4 for Updated Exemptions", "Submit New Website Design",
            "Submit Overtime Request Forms", "Submit Questions Regarding New NDA", "Submit Refund Report for 2020 Recall", "Submit Signed NDA", "Submitted Reports",
            "Sumit Travel Expenses for Recent Trip", "Support Dept Budget Report", "Support Team Evaluation Report", "Take Forklift to Service Center", "Territory Sales Breakdown Report",
            "Test New Automation App", "Tradershow Flight", "Tradeshow Marketing Message", "Training Material Distribution Schedule", "Training",
            "Try New Touch-Enabled WinForms Apps", "Update address", "Update Customer Shipping Profiles", "Update Database with New Leads", "Update Employee Files with New NDA",
            "Update NDA Agreement", "Update Personnel Files", "Update Revenue Projections", "Update Sales Strategy Documents", "Update Server with Service Packs",
            "Update Your Profile on Website", "Upgrade Apps to Windows RT or stay with WinForms", "Upgrade Personal Computers", "Upgrade Server Hardware", "Walk Thru with Shipping Companies",
            "Website Re-Design Plan", "Year End Support Summary Report"
        };
        public static string[] EmployeeTaskCategories = {
            "#00FFFFFF", "#FF000000", "#FF00008B", "#FF0000FF", "#FF008000",
            "#FF800080", "#FF8B0000", "#FFFF0000", "#FFFFA500"
        };
        public static string[] CustomerCommunicationTypes = {
            "Email", "Chat", "Phone Call", "Video Conference"
        };
        public static string[] CustomerCommunicationPurposes = {
            "",
            "Follow-up and see what customers thought of our products."
        };
        public static string[] EvaluationSubjects = {
            "2020 Employee Review",
            "2021 Employee Review",
            "2022 Employee Review",
            "2023 Employee Review",
            "2024 Employee Review",
            "2025 Employee Review",
            "John wins CEO of the Year award.",
            "Google Adwords and how we should deal with SEO",
            "Discussion about long-term strategy and how to improve morale."
        };
        public static string[] EvaluationDescriptions = {
            "Engineer", "Trainer", "QA Engineer", "Sales Assistant", "Test Coordinator",
            "Support Assistant", "Retail Coordinator", "Director of Engineering", "Online Sales Manager",
            "Retail Sales Manager", "Probation: Sales Assistant", "Probation: Support Assistant"
        };
        public static string[] EmployeeTaskDescriptions = {
            "It will take about an hour to go over your benefits. Please plan accordingly.",
            "Need to discuss new retail strategies with sales team. Please coordinate everything and make sure everyone is present.",
            "I need a flight arranged for the tradeshow in Altlanta. Prefer window seat near the front of the plane.",
            "Changes in marketing strategy require an update to our direct sales strategy. The report has to be completed by month's end to submission to the CEO.Ed Holmes: As you will see in my report, I do not recommend any major changes.",
            "The new NDA must be signed for continued employment at DevAV. Do not ignore this task as you will be terminated if not signed. The sensitive nature of our job responsibilities demands that we hold ourselves to the highest standards."
        };
        public static string[] OrderTerms = {
            "15 Days", "30 Days"
        };
    }
}
