namespace Yourtime.Financial.Domain.Models;

public class AccountMapping 
{
    public string Id { get; set; }
    public string ParentAccountId { get; set; }
    public string ChildAccountId { get; set; }
}