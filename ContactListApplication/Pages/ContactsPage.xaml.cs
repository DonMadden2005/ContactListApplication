using ContactListApplication.Models;
using System.Collections.ObjectModel;

namespace ContactListApplication.Pages;

public partial class ContactsPage : ContentPage
{
    public ObservableCollection<ContactGroup> GroupedContacts { get; set; }

    public ContactsPage()
    {
        InitializeComponent();

        GroupedContacts = new ObservableCollection<ContactGroup>();
        BindingContext = this;

        LoadContacts();
    }

    void LoadContacts()
    {
        var contacts = new List<PersonContact>
        {
            new PersonContact { Name="Alice Brown", Phone="111-1111", Image="avatarone.png"},
            new PersonContact { Name="Aaron Smith", Phone="111-2222", Image="avatartwo.png"},
            new PersonContact { Name="Ava Johnson", Phone="111-3333", Image="avatarthree.png"},

            new PersonContact { Name="Brian Clark", Phone="222-1111", Image="avatarfour.png"},
            new PersonContact { Name="Bella White", Phone="222-2222", Image="avatarfive.png"},
            new PersonContact { Name="Ben Adams", Phone="222-3333", Image="avatarone.png"},

            new PersonContact { Name="Chris Green", Phone="333-1111", Image="avatartwo.png"},
            new PersonContact { Name="Cathy Hall", Phone="333-2222", Image="avatarthree.png"},
            new PersonContact { Name="Carl Young", Phone="333-3333", Image="avatarfour.png"},
        };

        GroupedContacts.Add(new ContactGroup("A", contacts.Where(c => c.Name.StartsWith("A"))));
        GroupedContacts.Add(new ContactGroup("B", contacts.Where(c => c.Name.StartsWith("B"))));
        GroupedContacts.Add(new ContactGroup("C", contacts.Where(c => c.Name.StartsWith("C"))));
    }

    async void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var contact = e.CurrentSelection.FirstOrDefault() as PersonContact;
        if (contact == null)
            return;

        await DisplayAlert("Contact Selected", contact.Name, "OK");

        ((CollectionView)sender).SelectedItem = null;
    }
}