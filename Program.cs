using Spectre.Console;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;

namespace FranchiseMarketSystem
{
    // ===================== BRAND CLASS =====================
    public class Brand
    {
        private string brandName;
        private string description;
        private string franchisorName;
        private string estimatedROI;
        private string franchiseTerm;
        private decimal investmentCapital;
        private decimal franchiseFee;

        public string BrandName => brandName;
        public string Description => description;
        public string FranchisorName => franchisorName;
        public string EstimatedROI => estimatedROI;
        public string FranchiseTerm => franchiseTerm;
        public decimal InvestmentCapital => investmentCapital;
        public decimal FranchiseFee => franchiseFee;

        public Brand(string brandName, string description, string franchisorName, string estimatedROI, string franchiseTerm, decimal investmentCapital, decimal franchiseFee)
        {
            this.brandName = brandName?.Trim() ?? string.Empty;
            this.description = description?.Trim() ?? string.Empty;
            this.franchisorName = franchisorName?.Trim() ?? string.Empty;
            this.estimatedROI = estimatedROI?.Trim() ?? string.Empty;
            this.franchiseTerm = franchiseTerm?.Trim() ?? string.Empty;
            this.investmentCapital = investmentCapital;
            this.franchiseFee = franchiseFee;
        }
    }

    public class Application
    {
        public string BrandName { get; }
        public string FranchiseeUsername { get; }
        public string FranchisorUsername { get; }
        public string ContactNumber { get; }
        public string EmailAddress { get; }

        public string Status { get; set; } // "Pending", "Approved", "Rejected"
        public DateTime DateApplied { get; set; }
        public DateTime? DateApproved { get; set; }

       
        public string WelcomeMessage { get; set; }

        // Constructor
        public Application(string brandName, string franchiseeUsername, string franchisorUsername, string contactNumber, string email)
        {
            BrandName = brandName?.Trim() ?? string.Empty;
            FranchiseeUsername = franchiseeUsername?.Trim() ?? string.Empty;
            FranchisorUsername = franchisorUsername?.Trim() ?? string.Empty;
            ContactNumber = contactNumber?.Trim() ?? string.Empty;
            EmailAddress = email?.Trim() ?? string.Empty;

            Status = "Pending";
            DateApplied = DateTime.Now;
            DateApproved = null;
            WelcomeMessage = string.Empty;
        }
    }

    // ===================== REPORT RECORD (replaces BrowseRecord) =====================
    public class ReportRecord
    {
      
        public string ReportType { get; }
        public string FranchisorName { get; }
        public string BrandName { get; }
        public string FranchiseeName { get; }
        public DateTime Date { get; }

        public ReportRecord(string reportType, string franchisor, string brand, string franchisee)
        {
            ReportType = reportType ?? "Browse";
            FranchisorName = franchisor ?? string.Empty;
            BrandName = brand ?? string.Empty;
            FranchiseeName = franchisee ?? string.Empty;
            Date = DateTime.Now.Date;
        }

        // constructor used when loading with explicit date
        public ReportRecord(string reportType, string franchisor, string brand, string franchisee, DateTime date)
        {
            ReportType = reportType ?? "Browse";
            FranchisorName = franchisor ?? string.Empty;
            BrandName = brand ?? string.Empty;
            FranchiseeName = franchisee ?? string.Empty;
            Date = date.Date;
        }
    }

    // ===================== USER BASE CLASS =====================
    public abstract class User
    {
        private string username;
        private string password;
        private string role;

        public string Username
        {
            get => username;
            protected set
            {
                if (!string.IsNullOrWhiteSpace(value)) username = value.Trim();
            }
        }

        public string Password
        {
            get => password;
            protected set
            {
                if (!string.IsNullOrWhiteSpace(value)) password = value;
            }
        }

        public string Role
        {
            get => role;
            protected set
            {
                if (!string.IsNullOrWhiteSpace(value)) role = value.Trim();
            }
        }

        protected User(string username, string password, string role)
        {
            Username = username;
            Password = password;
            Role = role;
        }

        public abstract void Login();
        public abstract void Logout();
        public abstract void Register();
    }

    // ===================== INTERFACES =====================
    public interface IBrandManagement
    {
        void RegisterBrand();
        void DeleteBrand();
        void ViewBrands();
    }

    public interface IApplicationManagement
    {
        void ApplyForFranchise();
        void ViewApplications();
    }

    // ===================== FRANCHISOR CLASS =====================
    public class Franchisor : User, IBrandManagement
    {
        public Franchisor(string username, string password) : base(username, password, "Franchisor") { }

        public override void Login()
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(
                new FigletText("Franchise Market System")
                    .Centered()
                    .Color(Color.Blue));
            AnsiConsole.MarkupLine($"[grey]{DateTime.Now:f}[/]\n");
            AnsiConsole.MarkupLine($"[blue bold]Welcome Franchisor {Username}![/]");
            FranchisorMenu();
        }

        public override void Logout() => AnsiConsole.MarkupLine("[grey]Logged out successfully.[/]");
        public override void Register() => AnsiConsole.MarkupLine($"[green]Account created for Franchisor {Username}.[/]");

        // ===================== BRAND MANAGEMENT =====================
        public void RegisterBrand()
        {
            AnsiConsole.MarkupLine("[blue]Register a new brand[/]");
            Console.Write("Enter brand name: ");
            string brandName = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(brandName))
            {
                AnsiConsole.MarkupLine("[red]Brand name cannot be empty.[/]");
                return;
            }

            if (Program.brands.Any(b => b.BrandName.Equals(brandName, StringComparison.OrdinalIgnoreCase)
                && b.FranchisorName.Equals(this.Username, StringComparison.OrdinalIgnoreCase)))
            {
                AnsiConsole.MarkupLine("[red]You already registered a brand with that name.[/]");
                return;
            }

            Console.Write("Enter brand description: ");
            string description = Console.ReadLine()?.Trim();
            Console.Write("Enter estimated ROI (e.g. 1-2 years): ");
            string roi = Console.ReadLine()?.Trim();
            Console.Write("Enter franchise term (e.g. 5 years): ");
            string term = Console.ReadLine()?.Trim();

            decimal capital = ReadDecimal("Enter investment capital: ");
            decimal fee = ReadDecimal("Enter franchise fee: ");

            Program.brands.Add(new Brand(brandName, description, this.Username, roi, term, capital, fee));
            Program.SaveAll();
            AnsiConsole.MarkupLine("[green]Brand '{0}' registered successfully.[/]", brandName);
        }

        // Replace Franchisor.DeleteBrand with this improved implementation
        public void DeleteBrand()
        {
            var myBrands = Program.brands
                .Where(b => b.FranchisorName.Equals(this.Username, StringComparison.OrdinalIgnoreCase))
                .Select(b => b.BrandName)
                .OrderBy(n => n)
                .ToList();

            if (!myBrands.Any())
            {
                AnsiConsole.MarkupLine("[grey]You have no brands to delete.[/]");
                return;
            }

          
            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[blue]Select a brand to delete (or Cancel):[/]")
                    .AddChoices(myBrands.Concat(new[] { "Cancel" })));

            if (choice == "Cancel")
                return;

            var found = Program.brands.FirstOrDefault(b =>
                b.BrandName.Equals(choice, StringComparison.OrdinalIgnoreCase) &&
                b.FranchisorName.Equals(this.Username, StringComparison.OrdinalIgnoreCase));

            if (found == null)
            {
                AnsiConsole.MarkupLine("[red]Selected brand not found (it may have been removed).[/]");
                return;
            }

            // Confirm deletion
            bool confirm = AnsiConsole.Confirm($"Are you sure you want to delete brand [red]{found.BrandName}[/]? This will also remove related applications and report entries.");
            if (!confirm)
            {
                AnsiConsole.MarkupLine("[grey]Deletion cancelled.[/]");
                return;
            }

            // Remove brand
            Program.brands.RemoveAll(b => b.BrandName.Equals(found.BrandName, StringComparison.OrdinalIgnoreCase)
                                          && b.FranchisorName.Equals(this.Username, StringComparison.OrdinalIgnoreCase));

            // Remove related applications and reports
            int removedApps = Program.applications.RemoveAll(a => a.BrandName.Equals(found.BrandName, StringComparison.OrdinalIgnoreCase));
            int removedReports = Program.reports.RemoveAll(r => r.BrandName.Equals(found.BrandName, StringComparison.OrdinalIgnoreCase)
                                                                && r.FranchisorName.Equals(this.Username, StringComparison.OrdinalIgnoreCase));

            Program.SaveAll();

            AnsiConsole.MarkupLine("[green]Brand '{0}' deleted.[/]", found.BrandName);
            if (removedApps > 0) AnsiConsole.MarkupLine("[grey]{0} related application(s) removed.[/]", removedApps);
            if (removedReports > 0) AnsiConsole.MarkupLine("[grey]{0} related report record(s) removed.[/]", removedReports);
        }

        public void ViewBrands()
        {
            var myBrands = Program.brands.Where(b => b.FranchisorName.Equals(this.Username, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!myBrands.Any())
            {
                AnsiConsole.MarkupLine("[grey]No brands registered.[/]");
                return;
            }

            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.Centered();
            table.AddColumn("[blue]Brand[/]");
            table.AddColumn("[blue]Description[/]");
            table.AddColumn("[blue]ROI[/]");
            table.AddColumn("[blue]Term[/]");
            table.AddColumn("[blue]Investment[/]");
            table.AddColumn("[blue]Fee[/]");

            foreach (var b in myBrands)
                table.AddRow(b.BrandName, b.Description, b.EstimatedROI, b.FranchiseTerm,
                    b.InvestmentCapital.ToString("N2"), b.FranchiseFee.ToString("N2"));

            AnsiConsole.Write(table);
        }

        // ===================== VIEW APPLICATIONS =====================
        private void ViewApplicationsForMyBrands()
        {
            var myApps = Program.applications
                .Where(a => a.FranchisorUsername.Equals(this.Username, StringComparison.OrdinalIgnoreCase))
                .OrderBy(a => a.DateApplied)
                .ToList();

            if (!myApps.Any())
            {
                AnsiConsole.MarkupLine("[grey]No applications for your brands yet.[/]");
                return;
            }

            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.AddColumn("[blue]Index[/]");
            table.AddColumn("[blue]Brand[/]");
            table.AddColumn("[blue]Franchisee[/]");
            table.AddColumn("[blue]Contact[/]");
            table.AddColumn("[blue]Email[/]");
            table.AddColumn("[blue]Status[/]");
            table.AddColumn("[blue]Applied On[/]");

            for (int i = 0; i < myApps.Count; i++)
            {
                var a = myApps[i];
                string statusMarkup = a.Status switch
                {
                    "Approved" => "[green]Approved[/]",
                    "Rejected" => "[red]Rejected[/]",
                    "Pending" => "[yellow]Pending[/]",
                    _ => a.Status
                };
                table.AddRow(
                    i.ToString(),
                    a.BrandName,
                    a.FranchiseeUsername,
                    string.IsNullOrWhiteSpace(a.ContactNumber) ? "-" : a.ContactNumber,
                    string.IsNullOrWhiteSpace(a.EmailAddress) ? "-" : a.EmailAddress,
                    statusMarkup,
                    a.DateApplied.ToString("d")
                );
            }

            AnsiConsole.Write(table);
        }

        // ===================== APPROVE/REJECT APPLICATIONS =====================
        private void ManageApplications()
        {
            var pendingApps = Program.applications
                .Where(a => a.FranchisorUsername.Equals(this.Username, StringComparison.OrdinalIgnoreCase)
                            && a.Status == "Pending")
                .OrderBy(a => a.DateApplied)
                .ToList();

            if (!pendingApps.Any())
            {
                AnsiConsole.MarkupLine("[grey]No pending applications to manage.[/]");
                return;
            }

            // Display pending applications
            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.Title("[yellow]PENDING APPLICATIONS[/]");
            table.AddColumn("[blue]Index[/]");
            table.AddColumn("[blue]Brand[/]");
            table.AddColumn("[blue]Franchisee[/]");
            table.AddColumn("[blue]Contact[/]");
            table.AddColumn("[blue]Email[/]");
            table.AddColumn("[blue]Applied On[/]");

            for (int i = 0; i < pendingApps.Count; i++)
            {
                var a = pendingApps[i];
                table.AddRow(
                    i.ToString(),
                    a.BrandName,
                    a.FranchiseeUsername,
                    string.IsNullOrWhiteSpace(a.ContactNumber) ? "-" : a.ContactNumber,
                    string.IsNullOrWhiteSpace(a.EmailAddress) ? "-" : a.EmailAddress,
                    a.DateApplied.ToString("d")
                );
            }

            AnsiConsole.Write(table);

            // Select application to manage
            Console.Write("\nEnter application index to manage (or -1 to cancel): ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index < 0 || index >= pendingApps.Count)
            {
                if (index != -1)
                    AnsiConsole.MarkupLine("[red]Invalid index.[/]");
                return;
            }

            var selectedApp = pendingApps[index];

            // Get the brand details
            var brand = Program.brands.FirstOrDefault(b => b.BrandName == selectedApp.BrandName);

            if (brand == null)
            {
                AnsiConsole.MarkupLine("[red]Brand information not found.[/]");
                return;
            }

            // Show receipt instead of application details
            ShowFranchiseReceipt(brand, selectedApp);

            // Choose action
            var action = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("\n[blue]What would you like to do?[/]")
                .AddChoices("Approve", "Reject", "Cancel"));

            if (action == "Cancel")
                return;

            if (action == "Approve")
            {
                selectedApp.Status = "Approved";
                selectedApp.DateApproved = DateTime.Now.Date;

                // Set in-memory welcome message (not persisted to applications.txt)
                selectedApp.WelcomeMessage = $"Congratulations {selectedApp.FranchiseeUsername}! " +
                                             $"Your application for {selectedApp.BrandName} has been approved. " +
                                             $"Welcome to our franchise family! We're excited to have you as our business partner.";

                Program.SaveAll();
                AnsiConsole.MarkupLine("[green]✓ Application approved successfully![/]");
                AnsiConsole.MarkupLine("[green]Franchisee '{0}' can now start their business with '{1}'.[/]",
                    selectedApp.FranchiseeUsername, selectedApp.BrandName);
                AnsiConsole.MarkupLine("[grey]Welcome message has been sent.[/]");
            }
            else if (action == "Reject")
            {
                Console.Write("Enter reason for rejection (optional): ");
                string reason = Console.ReadLine()?.Trim();

                selectedApp.Status = "Rejected";
                // Store rejection reason in-memory as welcome message (still not persisted)
                selectedApp.WelcomeMessage = string.IsNullOrWhiteSpace(reason)
                    ? "Your application has been rejected. Please contact the franchisor for more information."
                    : $"Application Rejected: {reason}";

                Program.SaveAll();
                AnsiConsole.MarkupLine("[red] Application rejected.[/]");
            }
        }

        // ===================== SHOW FRANCHISE RECEIPT =====================
        private void ShowFranchiseReceipt(Brand brand, Application app)
        {
            AnsiConsole.MarkupLine("\n");

            var receiptTable = new Table();
            receiptTable.Border(TableBorder.Rounded);
            receiptTable.BorderColor(Color.Blue);
            receiptTable.Title("[blue bold]═══════════════════════════════════════[/]");
            receiptTable.AddColumn(new TableColumn("[blue bold]FRANCHISE PURCHASE RECEIPT[/]").Centered());
            AnsiConsole.Write(receiptTable);

            var detailsTable = new Table();
            detailsTable.Border(TableBorder.Rounded);
            detailsTable.AddColumn("[grey]Field[/]");
            detailsTable.AddColumn("[white]Value[/]");

            detailsTable.AddRow("[blue]Brand Name[/]", $"[white bold]{brand.BrandName}[/]");
            detailsTable.AddRow("[blue]Franchisor[/]", brand.FranchisorName);
            detailsTable.AddRow("[blue]Franchisee[/]", app.FranchiseeUsername);
            detailsTable.AddRow("[blue]Contact Number[/]", string.IsNullOrWhiteSpace(app.ContactNumber) ? "-" : app.ContactNumber);
            detailsTable.AddRow("[blue]Email Address[/]", string.IsNullOrWhiteSpace(app.EmailAddress) ? "-" : app.EmailAddress);
            detailsTable.AddEmptyRow();
            detailsTable.AddRow("[yellow]Franchise Fee[/]", $"[yellow bold]{brand.FranchiseFee:N2}[/]");
            detailsTable.AddRow("[yellow]Investment Capital[/]", $"[yellow bold]{brand.InvestmentCapital:N2}[/]");
            detailsTable.AddRow("[green]Estimated ROI[/]", brand.EstimatedROI);
            detailsTable.AddRow("[green]Franchise Term[/]", brand.FranchiseTerm);
            detailsTable.AddEmptyRow();
            detailsTable.AddRow("[grey]Date Applied[/]", app.DateApplied.ToString("d"));
            detailsTable.AddRow("[grey]Current Status[/]", app.Status == "Approved" ? "[green]Approved[/]" : app.Status == "Rejected" ? "[red]Rejected[/]" : "[yellow]Pending Approval[/]");

            AnsiConsole.Write(detailsTable);

            var footerTable = new Table();
            footerTable.Border(TableBorder.Rounded);
            footerTable.BorderColor(Color.Grey);
            footerTable.AddColumn(new TableColumn("[grey]This purchase is pending franchisor approval[/]").Centered());
            AnsiConsole.Write(footerTable);
        }

        // ===================== REPORTS =====================
        public void ViewReports()
        {
            var type = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[blue]Choose report type:[/]")
                .AddChoices("Monthly", "Yearly"));

            var approvedApps = Program.applications
                .Where(a => a.Status == "Approved" && a.DateApproved.HasValue && a.FranchisorUsername == this.Username)
                .OrderBy(a => a.DateApproved.Value)
                .ToList();

            if (!approvedApps.Any())
            {
                AnsiConsole.MarkupLine("[grey]No approved applications to report.[/]");
                return;
            }

            if (type == "Monthly")
            {
                Console.Write("Enter filter (YYYY-MM or YYYY-MM-DD) or leave empty for all months: ");
                string input = Console.ReadLine()?.Trim();

                DateTime? filterMonth = null;
                DateTime? filterDay = null;
                if (!string.IsNullOrWhiteSpace(input))
                {
                    if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dDay))
                        filterDay = dDay.Date;
                    else if (DateTime.TryParseExact(input + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dMonth))
                        filterMonth = dMonth;
                    else
                        AnsiConsole.MarkupLine("[red]Invalid filter format. Showing all months.[/]");
                }

                var groups = approvedApps.GroupBy(a => new { a.DateApproved.Value.Year, a.DateApproved.Value.Month })
                                         .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month);

                foreach (var group in groups)
                {
                    if (filterDay.HasValue)
                    {
                        if (!group.Any(a => a.DateApproved.Value.Date == filterDay.Value.Date))
                            continue;
                    }
                    else if (filterMonth.HasValue)
                    {
                        if (!(group.Key.Year == filterMonth.Value.Year && group.Key.Month == filterMonth.Value.Month))
                            continue;
                    }

                    string monthTitle = $"{group.Key.Year}-{group.Key.Month:D2}";
                    AnsiConsole.MarkupLine($"[blue bold]=== Report for {monthTitle} ===[/]");

                    var table = new Table();
                    table.Border(TableBorder.Rounded);
                    table.AddColumn("[blue]Brand[/]");
                    table.AddColumn("[blue]Date Approved[/]");
                    table.AddColumn("[blue]Franchisee[/]");
                    table.AddColumn("[blue]Franchise Fee[/]");

                    decimal totalFee = 0;
                    IEnumerable<Application> rows = group.OrderBy(a => a.DateApproved.Value);
                    if (filterDay.HasValue)
                        rows = rows.Where(a => a.DateApproved.Value.Date == filterDay.Value.Date);

                    foreach (var app in rows)
                    {
                        var brand = Program.brands.FirstOrDefault(b => b.BrandName == app.BrandName);
                        decimal fee = brand?.FranchiseFee ?? 0;
                        totalFee += fee;

                        table.AddRow(app.BrandName, app.DateApproved.Value.ToString("yyyy-MM-dd"),
                            app.FranchiseeUsername, fee.ToString("N2"));
                    }

                    table.AddRow("[green bold]Total[/]", "-", "-", $"[green bold]{totalFee:N2}[/]");
                    AnsiConsole.Write(table);
                }
            }
            else // Yearly
            {
                Console.Write("Enter filter (YYYY or YYYY-MM) or leave empty for all years: ");
                string input = Console.ReadLine()?.Trim();

                int? filterYear = null;
                int? filterMonth = null;
                if (!string.IsNullOrWhiteSpace(input))
                {
                    if (DateTime.TryParseExact(input, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var ym))
                    {
                        filterYear = ym.Year;
                        filterMonth = ym.Month;
                    }
                    else if (int.TryParse(input, out var y) && input.Length == 4)
                    {
                        filterYear = y;
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]Invalid filter format. Showing all years.[/]");
                    }
                }

                var groupedByYear = approvedApps.GroupBy(a => a.DateApproved.Value.Year).OrderBy(g => g.Key);
                foreach (var yearGroup in groupedByYear)
                {
                    if (filterYear.HasValue && filterYear.Value != yearGroup.Key)
                        continue;

                    AnsiConsole.MarkupLine($"[blue bold]=== Yearly Summary for {yearGroup.Key} ===[/]");

                    var summaryTable = new Table();
                    summaryTable.Border(TableBorder.Rounded);
                    summaryTable.AddColumn("[blue]Month[/]");
                    summaryTable.AddColumn("[blue]Number of Franchisee[/]");
                    summaryTable.AddColumn("[blue]Total Amount[/]");

                    int totalCount = 0;
                    decimal totalAmount = 0m;

                    var monthlyGroups = yearGroup
                        .GroupBy(a => a.DateApproved.Value.Month)
                        .OrderBy(g => g.Key);

                    foreach (var mg in monthlyGroups)
                    {
                        if (filterMonth.HasValue && (yearGroup.Key != filterYear || mg.Key != filterMonth.Value))
                            continue;

                        int month = mg.Key;
                        int count = mg.Select(a => a.FranchiseeUsername).Distinct(StringComparer.OrdinalIgnoreCase).Count();
                        decimal monthSum = mg.Sum(a =>
                        {
                            var brand = Program.brands.FirstOrDefault(b => b.BrandName == a.BrandName);
                            return brand?.FranchiseFee ?? 0m;
                        });

                        totalCount += count;
                        totalAmount += monthSum;

                        summaryTable.AddRow($"{yearGroup.Key}-{month:D2}", count.ToString(), monthSum.ToString("N2"));
                    }

                    summaryTable.AddRow("[green bold]Total[/]", $"[green bold]{totalCount}[/]", $"[green bold]{totalAmount:N2}[/]");
                    AnsiConsole.Write(summaryTable);
                }
            }
        }

        // ===================== MENU =====================
        private void FranchisorMenu()
        {
            bool logout = false;
            while (!logout)
            {
                var choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                    .Title("[blue]=== FRANCHISOR MENU ===[/]")
                    .AddChoices("Register Brand", "View My Brands", "View All Applications", "Manage Applications (Approve/Reject)", "View Reports", "Delete Brand","Logout"));

                switch (choice)
                {
                    case "Register Brand": RegisterBrand(); break;
                    case "View My Brands": ViewBrands(); break;
                    case "View All Applications": ViewApplicationsForMyBrands(); break;
                    case "Manage Applications (Approve/Reject)": ManageApplications(); break;
                    case "View Reports": ViewReports(); break;
                    case "Delete Brand": DeleteBrand(); break;
                    case "Logout": logout = true; Logout(); break;
                }

                if (!logout)
                {
                    AnsiConsole.MarkupLine("\n[grey]Press any key to return to menu...[/]");
                    Console.ReadKey(true);
                }
            }
        }

        
        private decimal ReadDecimal(string prompt)
        {
            Console.Write(prompt);
            decimal value;
            while (!decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.InvariantCulture, out value) || value < 0)
                Console.Write("Invalid. Enter again: ");
            return value;
        }
    }

    // ===================== FRANCHISEE CLASS =====================
    public class Franchisee : User, IApplicationManagement
    {
        public Franchisee(string username, string password) : base(username, password, "Franchisee") { }

        public override void Login()
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(
                new FigletText("Franchise Market System")
                    .Centered()
                    .Color(Color.Blue));
            AnsiConsole.MarkupLine($"[grey]{DateTime.Now:f}[/]\n");
            AnsiConsole.MarkupLine($"[blue]Welcome Franchisee {Username}![/]");
            FranchiseeMenu();
        }

        public override void Logout() => AnsiConsole.MarkupLine("[grey]Logged out successfully.[/]");
        public override void Register() => AnsiConsole.MarkupLine($"[green]Account created for Franchisee {Username}.[/]");

        // -------------------- APPLY FOR FRANCHISE --------------------
        public void ApplyForFranchise()
        {
            AnsiConsole.MarkupLine("[blue]Buy a brand (creates an application pending approval)[/]");
            Console.Write("Enter brand name to buy: ");
            string brandName = Console.ReadLine()?.Trim();
            var brand = Program.brands.Find(b => b.BrandName.Equals(brandName, StringComparison.OrdinalIgnoreCase));

            if (brand == null)
            {
                AnsiConsole.MarkupLine("[red]Brand not found.[/]");
                return;
            }

            Console.Write("Enter contact number: ");
            string contact = Console.ReadLine();
            Console.Write("Enter email: ");
            string email = Console.ReadLine();

           
            var application = new Application(brand.BrandName, Username, brand.FranchisorName, contact, email)
            {
                DateApplied = DateTime.Now.Date
            };
            Program.applications.Add(application);

            // Record a report entry for the view/action
            Program.reports.Add(new ReportRecord("Browse", brand.FranchisorName, brand.BrandName, Username));

            Program.SaveAll();

           
            ShowDetailedReceipt(brand, application.DateApplied);

            AnsiConsole.MarkupLine("[yellow]Application submitted and is pending franchisor approval.[/]");
        }

        private void ShowDetailedReceipt(Brand brand, DateTime date)
        {
            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.Title("[blue]FRANCHISE PURCHASE RECEIPT[/]");
            table.AddColumn("[grey]Field[/]");
            table.AddColumn("[grey]Value[/]");

            table.AddRow("Brand Name", brand.BrandName);
            table.AddRow("Franchisor", brand.FranchisorName);
            table.AddRow("Franchise Fee", brand.FranchiseFee.ToString("N2"));
            table.AddRow("Investment Capital", brand.InvestmentCapital.ToString("N2"));
            table.AddRow("Estimated ROI", brand.EstimatedROI);
            table.AddRow("Franchise Term", brand.FranchiseTerm);
            table.AddRow("Date Purchased (applied)", date.ToString("d"));
            table.AddRow("Note", "[yellow]This purchase is pending franchisor approval.[/]");
            AnsiConsole.Write(table);

            AnsiConsole.MarkupLine("[grey]Thank you for your application.[/]");
        }

        // -------------------- VIEW MY APPLICATIONS --------------------
        public void ViewApplications()
        {
            var myApps = Program.applications
                .Where(a => a.FranchiseeUsername.Equals(Username, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(a => a.DateApplied)
                .ToList();

            if (!myApps.Any())
            {
                AnsiConsole.MarkupLine("[grey]No applications found.[/]");
                return;
            }

            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.AddColumn("[blue]Brand[/]");
            table.AddColumn("[blue]Status[/]");
            table.AddColumn("[blue]Applied On[/]");
            table.AddColumn("[blue]Approved On[/]");
            table.AddColumn("[blue]Welcome Message[/]");

            foreach (var a in myApps)
            {
                string statusMarkup = a.Status == "Approved" ? "[green]Approved[/]" : a.Status == "Rejected" ? "[red]Rejected[/]" : "[yellow]Pending[/]";
                table.AddRow(
                    a.BrandName,
                    statusMarkup,
                    a.DateApplied.ToString("d"),
                    a.DateApproved.HasValue ? a.DateApproved.Value.ToString("d") : "-",
                    string.IsNullOrWhiteSpace(a.WelcomeMessage) ? "-" : a.WelcomeMessage
                );
            }

            AnsiConsole.Write(table);
        }

        // -------------------- VIEW ALL BRANDS --------------------
        private void ViewAllBrands()
        {
            if (!Program.brands.Any())
            {
                AnsiConsole.MarkupLine("[grey]No brands available.[/]");
                return;
            }

            
            foreach (var b in Program.brands)
                Program.reports.Add(new ReportRecord("Browse", b.FranchisorName, b.BrandName, Username));

            Program.SaveAll();

            
            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.AddColumn("[blue]Brand Name[/]");
            table.AddColumn("[blue]Franchisor[/]");
            table.AddColumn("[blue]Description[/]");
            table.AddColumn("[blue]Estimated ROI[/]");
            table.AddColumn("[blue]Franchise Term[/]");
            table.AddColumn("[blue]Investment Capital[/]");
            table.AddColumn("[blue]Franchise Fee[/]");

            foreach (var b in Program.brands)
            {
                table.AddRow(
                    b.BrandName,
                    b.FranchisorName,
                    b.Description,
                    b.EstimatedROI,
                    b.FranchiseTerm,
                    b.InvestmentCapital.ToString("N2"),
                    b.FranchiseFee.ToString("N2")
                );
            }

            AnsiConsole.Write(table);
        }

      
        private void SearchBrands()
        {
            AnsiConsole.MarkupLine("[blue]Search brands[/]");
            Console.Write("Enter keyword: ");
            string key = Console.ReadLine()?.Trim();

            var results = Program.brands
                .Where(b => b.BrandName.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                            b.Description.Contains(key, StringComparison.OrdinalIgnoreCase) ||
                            b.FranchisorName.Contains(key, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (!results.Any())
            {
                AnsiConsole.MarkupLine("[grey]No results.[/]");
                return;
            }

           
            foreach (var b in results)
                Program.reports.Add(new ReportRecord("Browse", b.FranchisorName, b.BrandName, Username));

            Program.SaveAll();

            
            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.AddColumn("[blue]Brand Name[/]");
            table.AddColumn("[blue]Franchisor[/]");
            table.AddColumn("[blue]Description[/]");
            table.AddColumn("[blue]Estimated ROI[/]");
            table.AddColumn("[blue]Franchise Term[/]");
            table.AddColumn("[blue]Investment Capital[/]");
            table.AddColumn("[blue]Franchise Fee[/]");

            foreach (var b in results)
            {
                table.AddRow(
                    b.BrandName,
                    b.FranchisorName,
                    b.Description,
                    b.EstimatedROI,
                    b.FranchiseTerm,
                    b.InvestmentCapital.ToString("N2"),
                    b.FranchiseFee.ToString("N2")
                );
            }

            AnsiConsole.Write(table);
        }

        
        private void FranchiseeMenu()
        {
            bool logout = false;
            while (!logout)
            {
                var c = AnsiConsole.Prompt(new SelectionPrompt<string>()
                    .Title("[blue]=== FRANCHISEE MENU ===[/]")
                    .AddChoices("View All Brands", "Search Brands", "Buy a Brand", "View My Applications", "Logout"));

                switch (c)
                {
                    case "View All Brands": ViewAllBrands(); break;
                    case "Search Brands": SearchBrands(); break;
                    case "Buy a Brand": ApplyForFranchise(); break;
                    case "View My Applications": ViewApplications(); break;
                    case "Logout": logout = true; Logout(); break;
                }

                if (!logout)
                {
                    AnsiConsole.MarkupLine("\n[grey]Press any key to return to menu...[/]");
                    Console.ReadKey(true);
                }
            }
        }
    }

    
    public class Admin : User
    {
        public Admin(string username, string password) : base(username, password, "Admin") { }

        public override void Login()
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new FigletText("Franchise Market System").Centered().Color(Color.Blue));
            AnsiConsole.MarkupLine($"[grey]{DateTime.Now:f}[/]\n");
            AnsiConsole.MarkupLine($"[blue]Welcome Admin {Username}![/]");
            AdminMenu();
        }

        public override void Logout() => AnsiConsole.MarkupLine("[grey]Logged out successfully.[/]");
        public override void Register() => AnsiConsole.MarkupLine("[grey]Default Admin account already exists.[/]");

        // ===========
        private void ViewAllBrands()
        {
            if (Program.brands.Count == 0)
            {
                AnsiConsole.MarkupLine("[grey]No brands registered yet.[/]");
                return;
            }

            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.AddColumn("[blue]Brand Name[/]");
            table.AddColumn("[blue]Description[/]");
            table.AddColumn("[blue]Franchisor[/]");
            table.AddColumn("[blue]ROI[/]");
            table.AddColumn("[blue]Term[/]");
            table.AddColumn("[blue]Investment[/]");
            table.AddColumn("[blue]Franchise Fee[/]");

            foreach (var b in Program.brands)
            {
                table.AddRow(
                    b.BrandName,
                    b.Description,
                    b.FranchisorName,
                    b.EstimatedROI,
                    b.FranchiseTerm,
                    b.InvestmentCapital.ToString("N2"),
                    b.FranchiseFee.ToString("N2")
                );
            }

            AnsiConsole.Write(table);
        }

       
        private void ViewAllApplications()
        {
            if (Program.applications.Count == 0)
            {
                AnsiConsole.MarkupLine("[grey]No applications found.[/]");
                return;
            }

            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.AddColumn("[blue]Brand[/]");
            table.AddColumn("[blue]Franchisee[/]");
            table.AddColumn("[blue]Franchisor[/]");
            table.AddColumn("[blue]Status[/]");
            table.AddColumn("[blue]Applied On[/]");
            table.AddColumn("[blue]Approved On[/]");
            table.AddColumn("[blue]Welcome Message[/]");

            foreach (var a in Program.applications.OrderByDescending(x => x.DateApplied))
            {
                string statusMarkup = a.Status switch
                {
                    "Approved" => "[green]Approved[/]",
                    "Rejected" => "[red]Rejected[/]",
                    _ => "[yellow]Pending[/]"
                };

                table.AddRow(
                    a.BrandName,
                    a.FranchiseeUsername,
                    a.FranchisorUsername,
                    statusMarkup,
                    a.DateApplied.ToString("d"),
                    a.DateApproved.HasValue ? a.DateApproved.Value.ToString("d") : "-",
                    string.IsNullOrWhiteSpace(a.WelcomeMessage) ? "-" : a.WelcomeMessage
                );
            }

            AnsiConsole.Write(table);
        }

     
        private void ViewAllUsers()
        {
            if (Program.users.Count == 0)
            {
                AnsiConsole.MarkupLine("[grey]No users found.[/]");
                return;
            }

            var table = new Table();
            table.Border(TableBorder.Rounded);
            table.AddColumn("[blue]Username[/]");
            table.AddColumn("[blue]Role[/]");
            table.AddColumn("[blue]Brands Registered[/]");
            table.AddColumn("[blue]Applications Submitted[/]");

            foreach (var u in Program.users)
            {
                int brandCount = Program.brands.Count(b => b.FranchisorName == u.Username);
                int appCount = Program.applications.Count(a => a.FranchiseeUsername == u.Username);

                table.AddRow(
                    u.Username,
                    u.Role,
                    u.Role == "Franchisor" ? brandCount.ToString() : "-",
                    u.Role == "Franchisee" ? appCount.ToString() : "-"
                );
            }

            AnsiConsole.Write(table);
        }

        
        private void DeleteUserAccount()
        {
            Console.Write("Enter username to delete: ");
            string username = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                AnsiConsole.MarkupLine("[red]Username cannot be empty.[/]");
                return;
            }

            // Prevent current admin from deleting their own account
            if (username.Equals(this.Username, StringComparison.OrdinalIgnoreCase))
            {
                AnsiConsole.MarkupLine("[red]You cannot delete your own admin account.[/]");
                return;
            }

            var user = Program.users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                AnsiConsole.MarkupLine("[red]User not found.[/]");
                return;
            }

            // Remove user
            Program.users.Remove(user);

            // Remove user's brands if franchisor
            if (user.Role == "Franchisor")
                Program.brands.RemoveAll(b => b.FranchisorName.Equals(username, StringComparison.OrdinalIgnoreCase));

            // Remove user's applications if franchisee
            if (user.Role == "Franchisee")
                Program.applications.RemoveAll(a => a.FranchiseeUsername.Equals(username, StringComparison.OrdinalIgnoreCase));

            Program.SaveAll();
            AnsiConsole.MarkupLine("[green]User {0} deleted successfully.[/]", username);
        }


        private void ViewReportsAdmin()
        {
            var type = AnsiConsole.Prompt(new SelectionPrompt<string>()
                .Title("[blue]Choose report type:[/]")
                .AddChoices("Monthly", "Yearly"));

            var approvedApps = Program.applications
                .Where(a => a.Status == "Approved" && a.DateApproved.HasValue)
                .OrderBy(a => a.DateApproved.Value)
                .ToList();

            if (!approvedApps.Any())
            {
                AnsiConsole.MarkupLine("[grey]No approved applications to report.[/]");
                return;
            }

            if (type == "Monthly")
            {
                Console.Write("Enter filter (YYYY-MM or YYYY-MM-DD) or leave empty for all months: ");
                string input = Console.ReadLine()?.Trim();

                DateTime? filterMonth = null;
                DateTime? filterDay = null;
                if (!string.IsNullOrWhiteSpace(input))
                {
                    if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dDay))
                        filterDay = dDay.Date;
                    else if (DateTime.TryParseExact(input + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dMonth))
                        filterMonth = dMonth;
                    else
                        AnsiConsole.MarkupLine("[red]Invalid filter format. Showing all months.[/]");
                }

                var grouped = approvedApps.GroupBy(a => new { a.DateApproved.Value.Year, a.DateApproved.Value.Month })
                                          .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month);

                foreach (var group in grouped)
                {
                    if (filterDay.HasValue)
                    {
                        if (!group.Any(a => a.DateApproved.Value.Date == filterDay.Value.Date))
                            continue;
                    }
                    else if (filterMonth.HasValue)
                    {
                        if (!(group.Key.Year == filterMonth.Value.Year && group.Key.Month == filterMonth.Value.Month))
                            continue;
                    }

                    string monthTitle = $"{group.Key.Year}-{group.Key.Month:D2}";
                    AnsiConsole.MarkupLine($"[blue bold]=== Report for {monthTitle} ===[/]");

                    var table = new Table();
                    table.Border(TableBorder.Rounded);
                    table.AddColumn("[blue]Brand[/]");
                    table.AddColumn("[blue]Date Approved[/]");
                    table.AddColumn("[blue]Franchisor[/]");
                    table.AddColumn("[blue]Franchisee[/]");
                    table.AddColumn("[blue]Franchise Fee[/]");

                    decimal totalFee = 0;
                    IEnumerable<Application> rows = group.OrderBy(a => a.DateApproved.Value);
                    if (filterDay.HasValue)
                        rows = rows.Where(a => a.DateApproved.Value.Date == filterDay.Value.Date);

                    foreach (var app in rows)
                    {
                        var brand = Program.brands.FirstOrDefault(b => b.BrandName == app.BrandName);
                        decimal fee = brand?.FranchiseFee ?? 0;
                        totalFee += fee;

                        table.AddRow(
                            app.BrandName,
                            app.DateApproved.Value.ToString("yyyy-MM-dd"),
                            app.FranchisorUsername,
                            app.FranchiseeUsername,
                            fee.ToString("N2")
                        );
                    }

                    table.AddRow("[green bold]Total[/]", "-", "-", "-", $"[green bold]{totalFee:N2}[/]");
                    AnsiConsole.Write(table);
                }
            }
            else // Yearly
            {
                Console.Write("Enter filter (YYYY or YYYY-MM) or leave empty for all years: ");
                string input = Console.ReadLine()?.Trim();

                int? filterYear = null;
                int? filterMonth = null;
                if (!string.IsNullOrWhiteSpace(input))
                {
                    if (DateTime.TryParseExact(input, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var ym))
                    {
                        filterYear = ym.Year;
                        filterMonth = ym.Month;
                    }
                    else if (int.TryParse(input, out var y) && input.Length == 4)
                    {
                        filterYear = y;
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]Invalid filter format. Showing all years.[/]");
                    }
                }

                var groupedByYear = approvedApps.GroupBy(a => a.DateApproved.Value.Year).OrderBy(g => g.Key);
                foreach (var yearGroup in groupedByYear)
                {
                    if (filterYear.HasValue && filterYear.Value != yearGroup.Key)
                        continue;

                    AnsiConsole.MarkupLine($"[blue bold]=== Yearly Summary for {yearGroup.Key} ===[/]");

                    var summaryTable = new Table();
                    summaryTable.Border(TableBorder.Rounded);
                    summaryTable.AddColumn("[blue]Month[/]");
                    summaryTable.AddColumn("[blue]Number of Franchisee[/]");
                    summaryTable.AddColumn("[blue]Total Amount[/]");

                    int totalCount = 0;
                    decimal totalAmount = 0m;

                    var monthlyGroups = yearGroup
                        .GroupBy(a => a.DateApproved.Value.Month)
                        .OrderBy(g => g.Key);

                    foreach (var mg in monthlyGroups)
                    {
                        if (filterMonth.HasValue && (yearGroup.Key != filterYear || mg.Key != filterMonth.Value))
                            continue;

                        int month = mg.Key;
                        int count = mg.Select(a => a.FranchiseeUsername).Distinct(StringComparer.OrdinalIgnoreCase).Count();
                        decimal monthSum = mg.Sum(a =>
                        {
                            var brand = Program.brands.FirstOrDefault(b => b.BrandName == a.BrandName);
                            return brand?.FranchiseFee ?? 0m;
                        });

                        totalCount += count;
                        totalAmount += monthSum;

                        summaryTable.AddRow($"{yearGroup.Key}-{month:D2}", count.ToString(), monthSum.ToString("N2"));
                    }

                    summaryTable.AddRow("[green bold]Total[/]", $"[green bold]{totalCount}[/]", $"[green bold]{totalAmount:N2}[/]");
                    AnsiConsole.Write(summaryTable);
                }
            }
        }
        // ================= ADMIN MENU =================
        private void AdminMenu()
        {
            bool logout = false;
            while (!logout)
            {
                var choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                    .Title("[blue]=== ADMIN MENU ===[/]")
                    .AddChoices("View All Brands", "View All Applications", "View All User Accounts", "View Reports (Admin)", "Delete User Account", "Logout"));

                switch (choice)
                {
                    case "View All Brands": ViewAllBrands(); break;
                    case "View All Applications": ViewAllApplications(); break;
                    case "View All User Accounts": ViewAllUsers(); break;
                    case "View Reports (Admin)": ViewReportsAdmin(); break;
                    case "Delete User Account": DeleteUserAccount(); break;
                    case "Logout": logout = true; Logout(); break;
                }

                if (!logout)
                {
                    AnsiConsole.MarkupLine("\n[grey]Press any key to return to menu...[/]");
                    Console.ReadKey(true);
                }
            }
        }
    }

    // ===================== PROGRAM CLASS =====================
    public class Program
    {
   
        public static List<User> users = new List<User>();
        public static List<Brand> brands = new List<Brand>();   
        public static List<Application> applications = new List<Application>();
        public static List<ReportRecord> reports = new List<ReportRecord>();

   
        private static readonly string dataFolder = @"C:\Users\Jobelon Mahinay\Documents\MAHINAY";
        private static readonly string usersFile = Path.Combine(dataFolder, "users.txt");
        private static readonly string brandsFile = Path.Combine(dataFolder, "brands.txt");
        private static readonly string applicationsFile = Path.Combine(dataFolder, "applications.txt");
        private static readonly string reportsFile = Path.Combine(dataFolder, "reports.txt");

        static void Main(string[] args)
        {
           
            LoadAll();

           
            if (!users.Any())
            {
                users.Add(new Admin("admin", "admin123"));
                SaveAll();
            }

            MainMenu();
        }
        private static string EscapeField(string input)
        {
            if (input == null) return string.Empty;
            return input.Replace("|", "&#124;").Replace("\r", " ").Replace("\n", " ");
        }

        private static string UnescapeField(string input)
        {
            if (input == null) return string.Empty;
            return input.Replace("&#124;", "|");
        }

       
        private static DateTime ParseDateOnlyOrFallback(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return DateTime.Now.Date;

            if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
                return d.Date;

            if (DateTime.TryParseExact(input, "o", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                return d.Date;

            if (DateTime.TryParse(input, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out d))
                return d.Date;

            return DateTime.Now.Date;
        }



        public static void SaveAll()
        {
            try
            {
                Directory.CreateDirectory(dataFolder);

                // Users -> Username|Password|Role
                using (var sw = new StreamWriter(usersFile, false))
                {
                    foreach (var u in users)
                    {
                        string line = string.Join("|", new[]
                        {
                            EscapeField(u.Username),
                            EscapeField(u.Password),
                            EscapeField(u.Role)
                        });
                        sw.WriteLine(line);
                    }
                }

                // Brands -> BrandName|Description|FranchisorName|EstimatedROI|FranchiseTerm|InvestmentCapital|FranchiseFe
                using (var sw = new StreamWriter(brandsFile, false))
                {
                    foreach (var b in brands)
                    {
                        string line = string.Join("|", new[]
                        {
                            EscapeField(b.BrandName),
                            EscapeField(b.Description),
                            EscapeField(b.FranchisorName),
                            EscapeField(b.EstimatedROI),
                            EscapeField(b.FranchiseTerm),
                            b.InvestmentCapital.ToString(CultureInfo.InvariantCulture),
                            b.FranchiseFee.ToString(CultureInfo.InvariantCulture)
                        });
                        sw.WriteLine(line);
                    }
                }

               
                using (var sw = new StreamWriter(applicationsFile, false))
                {
                    foreach (var a in applications)
                    {
                        string dateApplied = a.DateApplied.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                        string dateApproved = a.DateApproved.HasValue ? a.DateApproved.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) : string.Empty;

                        string line = string.Join("|", new[]
                        {
                            EscapeField(a.BrandName),
                            EscapeField(a.FranchiseeUsername),
                            EscapeField(a.FranchisorUsername),
                            EscapeField(a.ContactNumber),
                            EscapeField(a.EmailAddress),
                            EscapeField(a.Status),
                            EscapeField(dateApplied),
                            EscapeField(dateApproved)
                        });
                        sw.WriteLine(line);
                    }
                }

                // Reports -> ReportType|FranchisorName|BrandName|FranchiseeName|Date(yyyy-MM-dd)
                using (var sw = new StreamWriter(reportsFile, false))
                {
                    foreach (var r in reports)
                    {
                        string date = r.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                        string line = string.Join("|", new[]
                        {
                            EscapeField(r.ReportType),
                            EscapeField(r.FranchisorName),
                            EscapeField(r.BrandName),
                            EscapeField(r.FranchiseeName),
                            EscapeField(date)
                        });
                        sw.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Failed to save data: {ex.Message}[/]");
            }
        }


        public static void LoadAll()
        {
            try
            {
                if (!Directory.Exists(dataFolder))
                    return;

                // Users
                if (File.Exists(usersFile))
                {
                    var lines = File.ReadAllLines(usersFile);
                    users.Clear();
                    foreach (var raw in lines)
                    {
                        if (string.IsNullOrWhiteSpace(raw)) continue;
                        var parts = raw.Split('|');
                        if (parts.Length < 3) continue;
                        string username = UnescapeField(parts[0]);
                        string password = UnescapeField(parts[1]);
                        string role = UnescapeField(parts[2]);

                        User u = role switch
                        {
                            "Admin" => new Admin(username, password),
                            "Franchisor" => new Franchisor(username, password),
                            "Franchisee" => new Franchisee(username, password),
                            _ => null
                        };
                        if (u != null) users.Add(u);
                    }
                }

                // Brands
                if (File.Exists(brandsFile))
                {
                    var lines = File.ReadAllLines(brandsFile);
                    brands.Clear();
                    foreach (var raw in lines)
                    {
                        if (string.IsNullOrWhiteSpace(raw)) continue;
                        var parts = raw.Split('|');
                        if (parts.Length < 7) continue;
                        string brandName = UnescapeField(parts[0]);
                        string description = UnescapeField(parts[1]);
                        string franchisorName = UnescapeField(parts[2]);
                        string estimatedROI = UnescapeField(parts[3]);
                        string franchiseTerm = UnescapeField(parts[4]);
                        decimal investmentCapital = decimal.TryParse(parts[5], NumberStyles.Any, CultureInfo.InvariantCulture, out var ic) ? ic : 0m;
                        decimal franchiseFee = decimal.TryParse(parts[6], NumberStyles.Any, CultureInfo.InvariantCulture, out var ff) ? ff : 0m;

                        brands.Add(new Brand(brandName, description, franchisorName, estimatedROI, franchiseTerm, investmentCapital, franchiseFee));
                    }
                }

                // Applications
                if (File.Exists(applicationsFile))
                {
                    var lines = File.ReadAllLines(applicationsFile);
                    applications.Clear();
                    foreach (var raw in lines)
                    {
                        if (string.IsNullOrWhiteSpace(raw)) continue;
                        var parts = raw.Split('|');
                       
                        if (parts.Length < 8) continue;
                        string brandName = UnescapeField(parts[0]);
                        string franchiseeUsername = UnescapeField(parts[1]);
                        string franchisorUsername = UnescapeField(parts[2]);
                        string contactNumber = UnescapeField(parts[3]);
                        string emailAddress = UnescapeField(parts[4]);
                        string status = UnescapeField(parts[5]);
                        string dateAppliedStr = UnescapeField(parts[6]);
                        string dateApprovedStr = UnescapeField(parts[7]);

                        var app = new Application(brandName, franchiseeUsername, franchisorUsername, contactNumber, emailAddress)
                        {
                            Status = string.IsNullOrWhiteSpace(status) ? "Pending" : status,
                            DateApplied = ParseDateOnlyOrFallback(dateAppliedStr),
                            DateApproved = string.IsNullOrWhiteSpace(dateApprovedStr) ? (DateTime?)null : ParseDateOnlyOrFallback(dateApprovedStr)
                            // WelcomeMessage remains default empty (in-memory only)
                        };
                        applications.Add(app);
                    }
                }

                // Reports
                if (File.Exists(reportsFile))
                {
                    var lines = File.ReadAllLines(reportsFile);
                    reports.Clear();
                    foreach (var raw in lines)
                    {
                        if (string.IsNullOrWhiteSpace(raw)) continue;
                        var parts = raw.Split('|');
                        if (parts.Length < 5) continue;
                        string reportType = UnescapeField(parts[0]);
                        string franchisor = UnescapeField(parts[1]);
                        string brand = UnescapeField(parts[2]);
                        string franchisee = UnescapeField(parts[3]);
                        string dateStr = UnescapeField(parts[4]);
                        DateTime date = ParseDateOnlyOrFallback(dateStr);
                        reports.Add(new ReportRecord(reportType, franchisor, brand, franchisee, date));
                    }
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Failed to load data: {ex.Message}[/]");
            }
        }

        // -------------------- UI & APP LOGIC --------------------
        private static void PrintHeader()
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(
                new FigletText("Franchise Market System")
                    .Centered()
                    .Color(Color.Blue));
            AnsiConsole.MarkupLine("[grey]" + DateTime.Now.ToString("f") + "[/]\n");
        }

        private static void MainMenu()
        {
            bool exit = false;

            while (!exit)
            {
                PrintHeader();
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .Title("[blue]=== MAIN MENU ===[/]")
                        .PageSize(5)
                        .AddChoices("Login", "Register", "Exit"));

                switch (choice)
                {
                    case "Login": LoginUser(); break;
                    case "Register": RegisterUser(); break;
                    case "Exit": exit = true; AnsiConsole.MarkupLine("[grey]Goodbye![/]"); break;
                }

                if (!exit)
                {
                    AnsiConsole.MarkupLine("\n[grey]Press any key to continue...[/]");
                    Console.ReadKey(true);
                }
            }
        }

        private static void LoginUser()
        {
            AnsiConsole.MarkupLine("[blue]Login[/]");
            Console.Write("Enter username: ");
            string username = Console.ReadLine()?.Trim();
            
            string password = AnsiConsole.Prompt(
                new TextPrompt<string>("Enter password: ")
                    .PromptStyle("red")
                    .Secret());

            User found = users.Find(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && u.Password == password);
            if (found != null)
            {
                found.Login();
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Invalid username or password.[/]");
            }
        }

        private static void RegisterUser()
        {
            AnsiConsole.MarkupLine("[blue]Register new user[/]");
            Console.Write("Enter username: ");
            string username = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(username))
            {
                AnsiConsole.MarkupLine("[red]Username cannot be empty.[/]");
                return;
            }

            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                AnsiConsole.MarkupLine("[red]Username already exists.[/]");
                return;
             
            }

            Console.Write("Enter password: ");
            string password = AnsiConsole.Prompt(
                new TextPrompt<string>("")
                    .PromptStyle("red")
                    .Secret());

            var role = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[blue]Select user type:[/]")
                    .AddChoices("Franchisor", "Franchisee"));

            User newUser = role switch
            {
                "Franchisor" => new Franchisor(username, password),
                "Franchisee" => new Franchisee(username, password),
                _ => null
            };

            if (newUser != null)
            {
                users.Add(newUser);
                SaveAll();
                newUser.Register();
            }
        }
    }
}