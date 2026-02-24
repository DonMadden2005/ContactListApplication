using ContactListApplication.Models;

namespace ContactListApplication.Pages;

public partial class ContactDetailsPage : ContentPage
{
    public ContactDetailsPage(PersonContact contact)
    {
        InitializeComponent();
        BindingContext = contact;
    }

    async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}