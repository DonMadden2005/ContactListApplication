using System.Collections.ObjectModel;

namespace ContactListApplication.Models;

public class ContactGroup : ObservableCollection<PersonContact>
{
    public string Title { get; set; }

    public ContactGroup(string title, IEnumerable<PersonContact> contacts)
        : base(contacts)
    {
        Title = title;
    }
}
