using PlainFiles.Core;

ManualCsvHelper csv = new ManualCsvHelper();
SimpleTextFile log = new SimpleTextFile("log.txt");
SimpleTextFile usersFile = new SimpleTextFile("users.txt");

List<string[]> people = csv.ReadCsv("people.csv");

List<string[]> usersList = usersFile.ReadAllLines()
    .Select(u => u.Split(','))
    .ToList();

var users = usersList;

string? currentUser = Login();
if (currentUser == null)
{
    Console.WriteLine("User blocked. Exiting...");
    return;
}

Log($"{currentUser} | User logged in.");

string option;
do
{
    option = Menu();

    switch (option)
    {
        case "1":
            AddPerson();
            break;

        case "2":
            ListPeople();
            break;

        case "3":
            EditPerson();
            break;

        case "4":
            DeletePerson();
            break;

        case "5":
            ReportByCity();
            break;

        case "6":
            SavePeople();
            break;

        case "0":
            Console.WriteLine("Going Out...");
            break;

        default:
            Console.WriteLine("Invalid Option");
            break;
    }

} while (option != "0");

string? Login()
{
    int attempts = 0;
    string lastAttemptUser = "";

    while (attempts < 3)
    {
        Console.WriteLine(" LOGIN ");
        Console.Write("Username: ");
        string? user = Console.ReadLine();
        lastAttemptUser = user ?? "";

        Console.Write("Password: ");
        string? pass = Console.ReadLine();

        var found = users.FirstOrDefault(u =>
            u[0].Equals(user, StringComparison.OrdinalIgnoreCase));

        if (found == null)
        {
            Console.WriteLine("Invalid user.");
            attempts++;
            continue;
        }

        bool isActive = bool.TryParse(found[2], out var a) ? a : false;
        if (!isActive)
        {
            Console.WriteLine("User is blocked.");
            return null;
        }

        if (found[1] == pass)
        {
            return found[0];
        }

        Console.WriteLine("Invalid password.");
        attempts++;
    }

    Console.WriteLine("Too many attempts. User blocked.");
    BlockUser(lastAttemptUser);
    return null;
}

void BlockUser(string usernameToBlock)
{
    for (int i = 0; i < users.Count; i++)
    {
        if (users[i][0].Equals(usernameToBlock, StringComparison.OrdinalIgnoreCase))
        {
            users[i][2] = "false";
            break;
        }
    }

    usersFile.WriteAllLines(users.Select(u => string.Join(",", u)).ToArray());
    Log($"{usernameToBlock} | User blocked after 3 failed attempts.");
}

string Menu()
{
    Console.WriteLine();
    Console.WriteLine("1. Add Person");
    Console.WriteLine("2. List Person");
    Console.WriteLine("3. Edit Person");
    Console.WriteLine("4. Delete Person");
    Console.WriteLine("5. Report by City");
    Console.WriteLine("6. Save Changes");
    Console.WriteLine("0. Exit");
    Console.Write("Choose a Option: ");

    return Console.ReadLine() ?? "";
}

void AddPerson()
{
    Console.WriteLine(" ADD PERSON ");

    int id;
    while (true)
    {
        Console.Write("ID (numérico & único): ");
        var idStr = Console.ReadLine();

        if (!int.TryParse(idStr, out id))
        {
            Console.WriteLine("ID debe ser numérico.");
            continue;
        }

        if (people.Any(p => p[0] == idStr))
        {
            Console.WriteLine("ID ya existe.");
            continue;
        }

        break;
    }

    string first;
    do
    {
        Console.Write("Name: ");
        first = Console.ReadLine() ?? "";
    } while (string.IsNullOrWhiteSpace(first));

    string last;
    do
    {
        Console.Write("Last Name: ");
        last = Console.ReadLine() ?? "";
    } while (string.IsNullOrWhiteSpace(last));

    string phone;
    do
    {
        Console.Write("Phone (only numbers): ");
        phone = Console.ReadLine() ?? "";
    } while (!phone.All(char.IsDigit));

    decimal balance;
    while (true)
    {
        Console.Write("Balance (positive): ");
        var balStr = Console.ReadLine();

        if (decimal.TryParse(balStr, out balance) && balance >= 0)
            break;

        Console.WriteLine("Invalid balance.");
    }

    Console.Write("City: ");
    string city = Console.ReadLine() ?? "";

    people.Add(new[]
    {
        id.ToString(),
        first,
        last,
        phone,
        balance.ToString(),
        city
    });

    Log($"{currentUser} | Person added (ID: {id}).");

    Console.WriteLine("Person added.");
}

void ListPeople()
{
    Console.WriteLine(" LIST ");

    Console.WriteLine("ID | Name | Last Name | Phone | Balance | City");
    foreach (var p in people)
    {
        Console.WriteLine($"{p[0]} | {p[1]} | {p[2]} | {p[3]} | {p[4]} | {p[5]}");
    }

    Log($"{currentUser} | Displayed people list.");
}

void EditPerson()
{
    Console.Write("Enter ID to edit: ");
    string id = Console.ReadLine() ?? "";

    var p = people.FirstOrDefault(x => x[0] == id);
    if (p == null)
    {
        Console.WriteLine("ID does not exist.");
        return;
    }

    Console.WriteLine("Press ENTER to keep the previous value.");

    Console.Write($"Names ({p[1]}): ");
    string first = Console.ReadLine()!;
    if (!string.IsNullOrWhiteSpace(first)) p[1] = first;

    Console.Write($"Last Names ({p[2]}): ");
    string last = Console.ReadLine()!;
    if (!string.IsNullOrWhiteSpace(last)) p[2] = last;

    Console.Write($"Phone ({p[3]}): ");
    string phone = Console.ReadLine()!;
    if (!string.IsNullOrWhiteSpace(phone) && phone.All(char.IsDigit))
        p[3] = phone;

    Console.Write($"Balance ({p[4]}): ");
    string bal = Console.ReadLine()!;
    if (!string.IsNullOrWhiteSpace(bal) && decimal.TryParse(bal, out var b) && b >= 0)
        p[4] = b.ToString();

    Console.Write($"City ({p[5]}): ");
    string city = Console.ReadLine()!;
    if (!string.IsNullOrWhiteSpace(city)) p[5] = city;

    Log($"{currentUser} | Person edited (ID: {id}).");

    Console.WriteLine("Updated person.");
}
void DeletePerson()
{
    Console.Write(" Enter ID to delete: ");
    string id = Console.ReadLine() ?? "";

    var p = people.FirstOrDefault(x => x[0] == id);
    if (p == null)
    {
        Console.WriteLine("ID does not exist.");
        return;
    }

    Console.WriteLine($"Data: {p[1]} {p[2]} - Phone: {p[3]} - Balance: {p[4]} - City: {p[5]}");
    Console.Write("¿Eliminar? (Y/N): ");

    if (Console.ReadLine()?.ToUpper() == "Y")
    {
        people.Remove(p);
        Log($"{currentUser} | Person deleted (ID: {id}).");
        Console.WriteLine("Deleted.");
    }
}

void ReportByCity()
{
    Console.WriteLine(" REPORT BY CITY ");

    var cities = people
        .GroupBy(p => p[5], StringComparer.OrdinalIgnoreCase)
        .ToList();

    decimal grandTotal = 0;

    foreach (var city in cities)
    {
        Console.WriteLine();
        Console.WriteLine($"City: {city.Key}");
        Console.WriteLine("ID | Name | Last Name | Balance");
        Console.WriteLine("-----------------------------");

        decimal subtotal = 0;

        foreach (var p in city)
        {
            decimal bal = decimal.Parse(p[4]);
            subtotal += bal;

            Console.WriteLine($"{p[0]} | {p[1]} | {p[2]} | {bal:N2}");
        }

        Console.WriteLine("-----------------------------");
        Console.WriteLine($"Total {city.Key}: {subtotal:N2}");

        grandTotal += subtotal;
    }

    Console.WriteLine("===============================");
    Console.WriteLine($"General Total: {grandTotal:N2}");

    Log($"{currentUser} | Showed report by city.");
}

void SavePeople()
{
    csv.WriteCsv("people.csv", people);
    Log($"{currentUser} | Saved file people.csv.");
    Console.WriteLine("Saved Data.");
}

void Log(string message)
{
    string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";
    var current = log.ReadAllLines().ToList();
    current.Add(line);
    log.WriteAllLines(current.ToArray());
}
