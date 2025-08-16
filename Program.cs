using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public class Email
{
    private static readonly Regex EmailRegex = new Regex(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    public string Address { get; private set; }
    public string Domain { get; private set; }

    public Email(string address)
    {
        Address = address.ToLower(); 
        if (IsValid())
        {
            Domain = Address.Split('@')[1]; 
        }
        else
        {
            Domain = null; 
        }
    }

    public bool IsValid()
    {
        return EmailRegex.IsMatch(Address);
    }
}

public class EmailGrouper
{
    public static void GroupEmails(string input)
    {
        var emails = input.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                          .Select(email => new Email(email.Trim()))
                          .ToList();

        var validGroups = emails
            .Where(email => email.IsValid())
            .GroupBy(email => email.Domain)
            .OrderBy(group => group.Key)
            .ToDictionary(group => group.Key, group => group.Select(email => email.Address).ToList());

        var invalidEmails = emails
            .Where(email => !email.IsValid())
            .Select(email => email.Address)
            .ToList();

        Console.WriteLine("Valid Email Groups:");
        foreach (var group in validGroups)
        {
            Console.WriteLine($"{group.Key} -> [{string.Join(", ", group.Value)}]");
        }

        Console.WriteLine("\nInvalid Emails:");
        if (invalidEmails.Any())
        {
            Console.WriteLine($"[{string.Join(", ", invalidEmails)}]");
        }
        else
        {
            Console.WriteLine("None");
        }
    }
}

namespace Email_Validator___Grouper
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter comma-separated emails:");
            string input = Console.ReadLine();
            EmailGrouper.GroupEmails(input);
        }
    }
}
